/** Prompt 5 dissolve loop + schema-29 idle-primary migration evidence (server authority). */
import { writeFileSync, mkdirSync } from 'node:fs';
import { join, dirname } from 'node:path';
import { fileURLToPath } from 'node:url';
import { legacyMap } from '../server/testing/legacy-save.mjs';
import { fixtureCommand } from '../server/testing/roster-fixture.mjs';
import { World } from '../server/testing/legacy-world.mjs';
import { cargoTotal } from '../server/field-logistics.mjs';
import { armyList } from '../server/progression.mjs';
import { testWorld } from '../server/testing/kingdom-fixture.mjs';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const outDir = join(root, 'docs/qa/evidence/world-art-pass-20261128/playthrough');
mkdirSync(outDir, { recursive: true });

const advance = (w, s) => { for (let i = 0; i < s * 10; i++) w.tick(0.1); };
const form = (w, p) => {
  if (p.commanderId && (p.troops + p.mythic) > 0) return;
  const troops = Math.max(1, p.reserveTroops || 0);
  fixtureCommand(w, p, { type: 'deploy-march', targetId: p.ownedCommanders.includes('captain') ? 'captain' : p.ownedCommanders[0], troops, units: { infantry: troops, archers: 0, cavalry: 0 }, mythic: 0 });
};
const total = (p) => armyList(p).reduce((n, a) => n + a.troops, 0) + p.reserveTroops + p.wounded.infantry + p.wounded.archers + p.wounded.cavalry;
const at = (a, b) => { a.x = b.x; a.z = b.z; };

const w = testWorld();
const session = w.join('WorldArt Guest');
const p = w.authenticate(session.token);
p.buildings.lumber = 0;
form(w, p);
const steps = [];
const note = (label, detail) => {
  const row = { label, ...detail };
  // Drop volatile fields so re-runs do not dirty the committed evidence file.
  delete row.time; delete row.report;
  steps.push(row);
};

note('city-formed', { homeFormations: w.snapshot(p.id).players[0].homeFormations.length, troops: p.troops, commanderId: p.commanderId });
const node = w.nodes[0];
const beforeWood = p.wood;
const troops = p.troops;
fixtureCommand(w, p, { type: 'disband-march' });
fixtureCommand(w, p, { type: 'form-and-send', targetId: 'captain', orderType: 'gather', jobId: node.id, troops, units: { infantry: troops, archers: 0, cavalry: 0 }, mythic: 0 });
note('deployed-gather', { deployed: p.deployed, target: p.target?.type, armies: w.snapshot(p.id).armies.length });
at(p, node);
advance(w, 5);
note('gathering', { cargo: cargoTotal(p), woodTreasury: p.wood, beforeWood });
fixtureCommand(w, p, { type: 'return' });
note('returning-visible', { deployed: p.deployed, state: p.state, armies: w.snapshot(p.id).armies.length, cargo: cargoTotal(p) });
advance(w, 30);
note('docked-dissolved', { deployed: p.deployed, commanderId: p.commanderId, armies: w.snapshot(p.id).armies.length, homeFormations: w.snapshot(p.id).players[0].homeFormations.length, wood: p.wood, cargo: cargoTotal(p), report: p.coreReports.find((r) => r.type === 'gathering')?.id || null });
const afterDock = total(p);
fixtureCommand(w, p, { type: 'form-and-send', targetId: 'captain', orderType: 'move', x: 18, z: 12, troops: afterDock, units: { infantry: afterDock, archers: 0, cavalry: 0 }, mythic: 0 });
note('form-again', { deployed: p.deployed, commanderId: p.commanderId, armies: w.snapshot(p.id).armies.length, total: total(p) });

// Pre-schema-29 idle primary + idle secondary
const w2 = testWorld();
const s2 = w2.join('Schema28 Guest');
const p2 = w2.authenticate(s2.token);
form(w2, p2);
p2.gold = 1000; p2.reserveTroops = 5; p2.reserveUnits.infantry = 5;
fixtureCommand(w2, p2, { type: 'unlock-commander', targetId: 'warden' });
fixtureCommand(w2, p2, { type: 'deploy-march', targetId: 'warden', troops: 5 });
const primaryTroops = p2.troops;
const primaryCommander = p2.commanderId;
const conserved = total(p2);
const save = structuredClone(w2.toSave());
save.schema = 28;
const migrated = World.fromSave(save);
const q = migrated.authenticate(s2.token);
const migration = {
  schema: migrated.toSave().schema,
  primaryCommander: q.commanderId,
  primaryTroops: q.troops,
  secondaryMarches: q.marches.length,
  homeFormations: migrated.snapshot(q.id).players.find((a) => a.id === q.id).homeFormations.length,
  reserveTroops: q.reserveTroops,
  conserved: total(q) === conserved && q.commanderId === '' && q.troops === 0 && q.reserveTroops === conserved,
  noBypass: q.commanderId === '' && migrated.snapshot(q.id).players.find((a) => a.id === q.id).homeFormations.length === 0,
};

const report = {
  prompt: 5,
  seedNote: 'server testWorld fixture; native Windows captures attach separately',
  dissolveLoop: steps,
  assertions: {
    returningMarchVisible: steps.find((s) => s.label === 'returning-visible')?.armies === 1,
    cargoCreditedOnce: (steps.find((s) => s.label === 'docked-dissolved')?.wood ?? 0) > beforeWood && steps.find((s) => s.label === 'docked-dissolved')?.cargo === 0,
    slotFreeAfterDock: steps.find((s) => s.label === 'docked-dissolved')?.homeFormations === 0 && steps.find((s) => s.label === 'docked-dissolved')?.commanderId === '',
    freshFormationNextDeparture: steps.find((s) => s.label === 'form-again')?.deployed === true,
  },
  schema28Migration: migration,
  meshyRemainingAuthorized: 520,
};
writeFileSync(join(outDir, 'dissolve-loop.json'), JSON.stringify(report, null, 2));
if (!report.assertions.returningMarchVisible || !report.assertions.cargoCreditedOnce || !report.assertions.slotFreeAfterDock || !report.assertions.freshFormationNextDeparture || !migration.conserved) {
  console.error(report);
  process.exit(1);
}
console.log('PASS Prompt 5 dissolve loop + schema-28 idle primary migration evidence');
console.log(JSON.stringify({ woodGain: steps.find((s) => s.label === 'docked-dissolved').wood - beforeWood, migration }, null, 2));
