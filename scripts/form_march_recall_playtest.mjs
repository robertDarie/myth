// Disposable guest gather → recall → Form March again. In-memory World only; never opens Host 18080 or real Saves.
import assert from 'node:assert/strict';
import { mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { activeMarches, cargoTotal } from '../server/field-logistics.mjs';
import { testWorld } from '../server/testing/kingdom-fixture.mjs';
import { fixtureCommand } from '../server/testing/roster-fixture.mjs';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const evidence = join(root, 'docs/qa/evidence/form-march-recall-20261204');
mkdirSync(evidence, { recursive: true });

const advance = (w, s) => { for (let i = 0; i < s * 10; i++) w.tick(0.1); };
const form = (w, p) => {
  if (p.commanderId && (p.troops + p.mythic) > 0) return;
  const troops = Math.max(1, p.reserveTroops || 0);
  fixtureCommand(w, p, { type: 'deploy-march', targetId: p.ownedCommanders.includes('captain') ? 'captain' : p.ownedCommanders[0], troops, units: { infantry: troops, archers: 0, cavalry: 0 }, mythic: 0 });
};
const command = (w, p, type, extra = {}) => fixtureCommand(w, p, { type, ...extra });
const at = (a, b) => { a.x = b.x; a.z = b.z; };

const w = testWorld();
const session = w.join('FormMarchGuest');
const p = w.authenticate(session.token);
form(w, p);
p.buildings.lumber = 0;

const node = w.nodes[0];
const beforeWood = p.wood;
const troops = p.troops;
assert.ok(troops > 0, 'guest must have ready troops before Form March');

command(w, p, 'disband-march');
assert.equal(p.commanderId, '');
assert.equal(activeMarches(p).length, 0);
assert.equal(p.reserveTroops, troops);

const snapForming = w.snapshot(p.id);
const me = snapForming.players.find(a => a.id === p.id);
assert.equal(me.activeMarches, 0);
assert.ok(me.marchSlots >= 1);
assert.equal(snapForming.armies.filter(a => a.ownerId === p.id).length, 0);
const selected = me.reserveTroops;
assert.ok(selected >= 1, 'reserves exist to select on Form March');

command(w, p, 'form-and-send', {
  targetId: 'captain',
  orderType: 'gather',
  jobId: node.id,
  troops,
  units: { infantry: troops, archers: 0, cavalry: 0 },
  mythic: 0
});
assert.equal(p.deployed, true);
assert.equal(activeMarches(p).length, 1);
assert.equal(p.target.type, 'gather');
assert.equal(w.snapshot(p.id).players.find(a => a.id === p.id).activeMarches, 1);

at(p, node);
advance(w, 5);
assert.ok(cargoTotal(p) > 0, 'cargo gathered before recall');

command(w, p, 'return');
assert.equal(p.target.type, 'return');
assert.equal(p.state, 'Returning');
const returningSnap = w.snapshot(p.id);
assert.equal(returningSnap.armies.find(a => a.ownerId === p.id)?.state, 'Returning');

advance(w, 40);
assert.equal(p.deployed, false);
assert.equal(p.commanderId, '');
assert.equal(activeMarches(p).length, 0);
assert.equal(cargoTotal(p), 0);
assert.ok(p.wood > beforeWood, 'delivered cargo credited once');
const deliveries = p.coreReports.filter(r => r.type === 'gathering');
assert.equal(deliveries.length, 1, 'exactly one delivery report');
assert.equal(deliveries[0].outcome, 'Delivered');
assert.equal(w.snapshot(p.id).armies.filter(a => a.ownerId === p.id).length, 0, 'march disappears on arrival');
assert.equal(w.snapshot(p.id).players.find(a => a.id === p.id).activeMarches, 0);

const nextTroops = p.reserveTroops;
command(w, p, 'form-and-send', {
  targetId: 'captain',
  orderType: 'move',
  x: p.homeX + 4,
  z: p.homeZ + 4,
  troops: nextTroops,
  units: { infantry: nextTroops, archers: 0, cavalry: 0 },
  mythic: 0
});
assert.equal(p.deployed, true);
assert.equal(activeMarches(p).length, 1);
assert.equal(p.commanderId, 'captain');
assert.equal(w.snapshot(p.id).players.find(a => a.id === p.id).activeMarches, 1);

const summary = {
  guest: 'FormMarchGuest',
  selectedWhileZeroDeployed: selected,
  marchSlots: me.marchSlots,
  copyWhileForming: {
    deployed: '0/' + me.marchSlots + ' marches deployed',
    selected: selected.toLocaleString('en-US') + ' troops selected'
  },
  returningObserved: true,
  deliveries: deliveries.length,
  deliveryOutcome: deliveries[0].outcome,
  marchGoneOnArrival: true,
  nextDepartureFormAndSend: true,
  woodBefore: beforeWood,
  woodAfter: p.wood
};
writeFileSync(join(evidence, 'api-lifecycle.json'), JSON.stringify(summary, null, 2));
console.log(JSON.stringify(summary, null, 2));
console.log('form_march_recall_playtest: PASS');
