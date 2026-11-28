/** Acceptance: explored land stays clear and shows live public camps; enemy marches stay vision-gated. */
import assert from 'node:assert/strict';
import { World } from '../server/testing/legacy-world.mjs';
import { cellIndex } from '../server/exploration.mjs';
import { formMarch } from '../server/testing/form-march.mjs';

const w = new World();
const session = w.join('Fog Guest');
const p = w.authenticate(session.token);
formMarch(w, p);

const camp = w.camps.find(c => Math.hypot(c.x - p.homeX, c.z - p.homeZ) > 16);
assert.ok(camp, 'need a distant camp');
const startX = camp.x, startZ = camp.z;

// Explore the camp cell with local vision, then leave.
p.x = camp.x; p.z = camp.z; w.tick(0.1);
assert.ok(p.explored.includes(cellIndex(camp)));
const seenHealth = w.snapshot(p.id).camps.find(c => c.id === camp.id).health;
assert.equal(w.snapshot(p.id).camps.find(c => c.id === camp.id).lastKnown, false);

p.x = p.homeX; p.z = p.homeZ; w.tick(0.1);
camp.health = Math.max(1, Math.floor(seenHealth / 2));
camp.x = startX + 2; camp.z = startZ + 1;
assert.ok(p.explored.includes(cellIndex({ x: startX, z: startZ })));

const after = w.snapshot(p.id).camps.find(c => c.id === camp.id);
assert.ok(after, 'explored land keeps the live public camp');
assert.equal(after.lastKnown, false);
assert.equal(after.health, camp.health);
assert.equal(after.x, camp.x);
assert.equal(after.z, camp.z);
assert.ok(!w.snapshot(p.id).camps.some(c => c.id === camp.id && c.x === startX && c.z === startZ && c.lastKnown), 'no lastKnown ghost at the old cell');

// Fog permanence after reconnect.
const loaded = World.fromSave(w.toSave());
const q = loaded.authenticate(session.token);
assert.ok(q.explored.includes(cellIndex({ x: startX, z: startZ })));
const live = loaded.snapshot(q.id).camps.find(c => c.id === camp.id);
assert.equal(live.lastKnown, false);
assert.equal(live.health, camp.health);

// Enemy march still requires vision and leaves no ghost.
const enemy = w.authenticate(w.join('Hidden host').token);
formMarch(w, enemy);
enemy.x = camp.x; enemy.z = camp.z; enemy.deployed = true; enemy.target = { type: 'move', x: camp.x + 1, z: camp.z };
p.x = enemy.x; p.z = enemy.z; w.tick(0.1);
assert.ok(w.snapshot(p.id).armies.some(a => a.id === enemy.id));
p.x = p.homeX; p.z = p.homeZ; w.tick(0.1);
assert.equal(w.snapshot(p.id).armies.some(a => a.id === enemy.id), false);

// Pass + nearby Forsaken patrol: explore, recall, pan with no friendlies — pass clear, patrol live, adjacent fog.
const gate = w.sites.find(s => s.kind === 'gate');
assert.ok(gate, 'need a kingdom pass');
const patrol = w.camps.find(c => c.id !== camp.id && Math.hypot(c.x - gate.x, c.z - gate.z) < 24) || camp;
const passCell = cellIndex(gate);
const oldPatrol = { x: patrol.x, z: patrol.z };
p.x = gate.x; p.z = gate.z; w.tick(0.1);
p.x = patrol.x; p.z = patrol.z; w.tick(0.1);
assert.ok(p.explored.includes(passCell));
assert.ok(p.explored.includes(cellIndex(patrol)));
p.x = p.homeX; p.z = p.homeZ; w.tick(0.1);
patrol.x = oldPatrol.x + 3; patrol.z = oldPatrol.z + 2;
const away = w.snapshot(p.id);
const liveGate = away.sites.find(s => s.id === gate.id);
const livePatrol = away.camps.find(c => c.id === patrol.id);
assert.ok(liveGate, 'explored pass stays on the map after recall');
assert.equal(liveGate.lastKnown, false);
assert.ok(livePatrol, 'explored patrol stays on explored land');
assert.equal(livePatrol.lastKnown, false);
assert.equal(livePatrol.x, patrol.x);
assert.equal(livePatrol.z, patrol.z);
assert.ok(!away.camps.some(c => c.id === patrol.id && c.x === oldPatrol.x && c.z === oldPatrol.z && c.lastKnown), 'no last-seen marker at the old patrol cell');
const unexplored = [...Array(64 * 64).keys()].find(i => !p.explored.includes(i));
assert.ok(unexplored !== undefined, 'adjacent unexplored sectors remain');
assert.equal(away.exploration.explored.includes(unexplored), false);

console.log(JSON.stringify({
  exploredClear: true,
  liveCampHealth: live.health,
  noEnemyGhost: true,
  passClearAfterRecall: true,
  livePatrolAtCurrentCell: true,
  noOldPatrolMarker: true,
  unexploredFogRemains: true,
  schema: loaded.toSave().schema,
}));
