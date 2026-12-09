// Public synthetic serialization fixture. Never opens a real save or server port.
import { readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { World } from '../server/world.mjs';

const output = fileURLToPath(new URL('../docs/qa/evidence/premium-polish-20261206/home-formation-fixture.json', import.meta.url));
const world = new World({ random: () => 0.4, now: () => 1 });
const joined = world.join('SyntheticFixture');
const wire = world.armySnapshot(world.players.get(joined.playerId));
const floatFields = new Set('attackX attackZ x z homeX homeZ targetX targetZ recovery defense damage speed heal gather pve mitigation'.split(' '));
const resources = ['food', 'wood', 'stone', 'gold', 'mana', 'aether'];
const troopKinds = ['infantry', 'archers', 'cavalry', 'veteranInfantry', 'veteranArchers', 'veteranCavalry', 'columnInfantry', 'columnArchers', 'columnCavalry', 'bulwarkInfantry', 'bulwarkArchers', 'bulwarkCavalry', 'titanInfantry', 'titanArchers', 'titanCavalry'];
const wireFields = Object.keys(wire).sort();
const formation = Object.fromEntries(wireFields.map((key, index) => {
  if (key === 'cargo') return [key, Object.fromEntries(resources.map((resource, i) => [resource, 101 + i]))];
  if (key === 'units') return [key, Object.fromEntries(troopKinds.map((kind, i) => [kind, 11 + i]))];
  if (key === 'route') return [key, [{ x: 14.25, z: 18.5 }, { x: 27.75, z: 31.25 }]];
  if (typeof wire[key] === 'boolean') return [key, true];
  if (typeof wire[key] === 'number') return [key, index + 3 + (floatFields.has(key) ? 0.25 : 0)];
  if (typeof wire[key] === 'string') return [key, 'synthetic-' + key];
  throw new Error('Unclassified live armySnapshot field ' + key);
}));
const scalarExpectations = [];
function walk(value, path = '') {
  if (value !== null && typeof value === 'object') {
    for (const [key, child] of Object.entries(value)) walk(child, path ? `${path}.${key}` : key);
  } else scalarExpectations.push({ path, value: String(value) });
}
walk(formation);
const fixture = { scope: 'Synthetic values for the exact live World.armySnapshot field set; no player/save data.', wireFields, scalarExpectations, snapshot: { version: 17, players: [{ id: 'synthetic-city', homeFormations: [formation] }] } };
const text = JSON.stringify(fixture, null, 2) + '\n';
if (process.argv.includes('--verify')) {
  if (readFileSync(output, 'utf8').replace(/^\uFEFF/, '').replaceAll('\r\n', '\n') !== text) throw new Error('Synthetic fixture differs from current live armySnapshot. Regenerate and rerun actual Unity review.');
  console.log(`PASS synthetic fixture matches all ${wireFields.length} live armySnapshot fields`);
} else {
  writeFileSync(output, text);
  console.log(`Generated ${wireFields.length} wire fields and ${scalarExpectations.length} nondefault scalar expectations`);
}
