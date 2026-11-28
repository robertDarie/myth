import { forsakenReason, hasSearchPin } from './forsaken.mjs';
import { WORLD_SIZE, cellIndex } from './world-map.mjs';
import { route, scoutRoute } from './navigation.mjs';
import { initializeLogistics, cargoTotal, activeMarches } from './field-logistics.mjs';
import { visible } from './exploration.mjs';
const terrainExplored = (p, point) => Array.isArray(p.explored) && p.explored.includes(cellIndex(point));
import { siteIsOpen } from './kingdom.mjs';
import { initializeFortification, territoryNear, TERRITORY_RULES } from './campaign.mjs';
import { allianceRole } from './social.mjs';
import { TROOP_TYPES, selection, readyFor, transfer, unitTotal, countOf, changeUnits, emptyUnits } from './troops.mjs';
import { randomUUID } from 'node:crypto';
import { COMMANDERS } from './content.mjs';
import { armyList, ensureHero, age } from './progression.mjs';
import { marchTroopCap } from './city.mjs';
const withinMarchShare = (p, troops, fail,commanderId=p.commanderId) => {
  const cap = marchTroopCap(p,commanderId);
  if (troops > cap) fail(`A single march can hold ${cap} mortal troops. Leave the rest in the city or use another march slot.`);
};
const dist = (a, b) => Math.hypot(a.x - b.x, a.z - b.z);
const point = c => [c.x, c.z].every(n => Number.isFinite(n) && n >= 1 && n <= WORLD_SIZE-1);
export function marchCommand(world, p, c, fail) {
  if (c.type === 'deploy-march' || c.type === 'form-and-send') {
    const chosen = selection(c, fail), { troops, mythic, units } = chosen;
    withinMarchShare(p, troops, fail,c.targetId);
    if (!readyFor(p, null, chosen)) fail('Not enough ready reserves of that troop type. Train units first.');
    if (!p.ownedCommanders.includes(c.targetId) || armyList(p).some(a => a.commanderId === c.targetId || a.secondaryCommanderId === c.targetId)) fail('Choose a recruited commander who is not leading another march.');
    // Fill the founding shell whenever it has no troops. A stuck deployed flag after
    // dissolve must not force a secondary march while move still addresses the primary.
    const shellEmpty = p.troops + p.mythic === 0 && !p.target && !p.recovery;
    let a;
    if (shellEmpty) {
      transfer(p, null, chosen); ensureHero(p, c.targetId);
      p.commanderId = c.targetId; p.secondaryCommanderId = ''; p.equippedRelic = '';
      p.troops = troops; p.mythic = mythic; p.units = units; p.rage = 0; p.shield = 0; p.shieldTime = 0;
      p.lastSkill = ''; p.lastSkillRole = ''; p.skillCasts = 0; p.nextActive = 'primary';
      p.target = null; p.state = 'Idle'; p.cooldown = 0; p.gatherClock = 0; p.recovery = 0;
      p.x = p.homeX; p.z = p.homeZ; initializeLogistics(p); p.deployed = false; p.health = world.stats(p).maxHealth; a = p;
    } else {
      if (armyList(p).filter(standing => standing.commanderId || standing.troops + standing.mythic > 0).length >= 5) fail('Five prepared formations already exist. Recall a march first.');
      a = { id: randomUUID(), ownerId: p.id, name: p.name + ' · March ' + (p.nextMarchNumber++),
        commanderId: c.targetId, secondaryCommanderId: '', equippedRelic: '', x: p.homeX, z: p.homeZ, homeX: p.homeX, homeZ: p.homeZ,
        troops, mythic, units, health: 1, xp: 0, level: 1, rage: 0, shield: 0, shieldTime: 0, lastSkill: '', lastSkillRole: '', skillCasts: 0, nextActive: 'primary',
        target: null, state: 'Idle', cooldown: 0, gatherClock: 0, recovery: 0 };
      transfer(p, null, chosen);
      ensureHero(p, c.targetId); p.marches.push(a); initializeLogistics(p); a.deployed = false; a.health = world.stats(a).maxHealth;
    }
    if (c.type === 'form-and-send') {
      if (activeMarches(p).length >= age(p).marches) fail('All deployment slots are in use. Return a march first.');
      const orderType = c.orderType || c.name;
      if (orderType === 'move') {
        if (!point(c)) fail(`Destination must be inside the map (1–${WORLD_SIZE-1}).`);
        if (!route(world, a, c)) fail('No authorized gate route from this march to that destination.');
        a.target = { type: 'move', x: c.x, z: c.z }; a.state = 'Marching'; a.deployed = true;
      } else if (orderType === 'gather') {
        const node = world.nodes.find(n => n.id === c.jobId);
        if (!node || (!visible(world,p,node)&&!terrainExplored(p,node)&&!p.discovery.some(r=>r.kind==='nodes'&&r.value.id===node.id))) fail('Resource unavailable.');
        if (!route(world, a, node)) fail('No authorized gate route from this march to that destination.');
        a.target = { type: 'gather', id: node.id }; a.gatherClock = 0; a.state = 'Gathering'; a.deployed = true;
      } else if (orderType === 'attack') {
        const camp = world.camps.find(e => e.id === c.jobId);
        const searched = camp && hasSearchPin(p, camp);
        const seen = camp && camp.spawned !== false && (visible(world, p, camp) || searched);
        const known = seen || (camp && terrainExplored(p, camp)) ? camp : p.discovery.find(r => r.kind === 'camps' && r.value.id === c.jobId)?.value;
        if (!camp || !known || (seen && camp.health <= 0)) fail('Camp unavailable or behind a locked gate.');
        if (p.numericVersion === 1) { const reason = forsakenReason(world, p, known); if (reason) fail(reason); }
        if (!route(world, a, known)) fail('No authorized gate route from this march to that destination.');
        a.target = { type: 'attack', id: camp.id, x: known.x, z: known.z, cycle: known.cycle ?? 0 }; a.state = 'Attacking'; a.deployed = true;
      } else fail('Choose a destination when forming a march.');
    }
    return true;
  }
  const types = ['move', 'attack', 'gather', 'return', 'stop', 'commander', 'pair-commander', 'unpair-commander', 'reinforce', 'flag', 'capture', 'equip-relic', 'unequip-relic', 'disband-march', 'configure-march'];
  if (!types.includes(c.type)) return false;
  const a = armyList(p).find(a => a.id === (c.marchId || p.id));
  if (!a) fail('That march does not belong to your city.');
  const requireRoute = destination => { if (!route(world, a, destination)) fail('No authorized gate route from this march to that destination.'); };
  if (c.type === 'return') { if(!a.deployed&&world.atHome(a)){a.target=null;a.state='Home';return true;}a.target = { type: 'return', x: p.homeX, z: p.homeZ }; a.state = 'Returning'; a.returnReason='Manual recall'; return true; }
  if (c.type === 'stop') { a.target = null; a.state = 'Idle'; return true; }
  const homeCompose = ['configure-march','commander','pair-commander','unpair-commander','reinforce','disband-march','equip-relic','unequip-relic'];
  if (!homeCompose.includes(c.type) && (!a.commanderId || (a.troops + a.mythic) < 1)) fail('Form a march before issuing field orders.');
  // Empty shells may be reassembled; a standing army still recovering cannot change formation or fight.
  if ((a.troops + a.mythic) > 0 && (a.health <= 0 || a.recovery > 0)) fail('This army is recovering at home.');
  if(homeCompose.includes(c.type)&&cargoTotal(a))fail('Return home and deliver cargo before changing this formation.');
  switch (c.type) {
    case 'move':
      if (!point(c)) fail(`Destination must be inside the map (1–${WORLD_SIZE-1}).`);
      requireRoute(c);
      a.target = { type: 'move', x: c.x, z: c.z }; break;
    case 'attack': {
      const camp = world.camps.find(e => e.id === c.targetId);
      const searched=camp&&hasSearchPin(p,camp);
      const seen=camp&&camp.spawned!==false&&(visible(world,p,camp)||searched);
      const known=seen||(camp&&terrainExplored(p,camp))?camp:p.discovery.find(r=>r.kind==='camps'&&r.value.id===c.targetId)?.value;
      if (!camp||!known || (seen&&camp.health<=0)) fail('Camp unavailable or behind a locked gate.');
      if(p.numericVersion===1){const reason=forsakenReason(world,p,known);if(reason)fail(reason);}
      requireRoute(known);
      a.target = { type: 'attack', id: camp.id,x:known.x,z:known.z,cycle:known.cycle??0 }; break;
    }
    case 'gather': {
      const node = world.nodes.find(n => n.id === c.targetId);
      if (!node || (!visible(world,p,node)&&!terrainExplored(p,node)&&!p.discovery.some(r=>r.kind==='nodes'&&r.value.id===node.id))) fail('Resource unavailable.');
      requireRoute(node);
      a.target = { type: 'gather', id: node.id }; a.gatherClock = 0; break;
    }
    case 'commander': {
      world.requireHome(a);
      const hero = COMMANDERS.find(h => h.id === c.targetId); if (!hero) fail('Unknown commander.');
      if (a.secondaryCommanderId === hero.id) fail('Unpair this companion before assigning them as primary.');
      if (armyList(p).some(other => other.id !== a.id && (other.commanderId === hero.id || other.secondaryCommanderId === hero.id))) fail('That commander already serves on another march.');
      if (!p.ownedCommanders.includes(hero.id)) fail('Acquire this commander through summons, shards or progression first.');
      ensureHero(p, hero.id); a.commanderId = hero.id; a.health = Math.min(a.health, world.stats(a).maxHealth); a.rage = 0; a.nextActive = 'primary'; return true;
    }
    case 'pair-commander': {
      world.requireHome(a);
      const hero = COMMANDERS.find(h => h.id === c.targetId); if (!hero) fail('Unknown commander.');
      if (hero.id === a.commanderId) fail('The primary commander cannot also be the companion.');
      if (!p.ownedCommanders.includes(hero.id)) fail('Acquire this commander through summons, shards or progression first.');
      if (armyList(p).some(other => other.commanderId === hero.id || (other.id !== a.id && other.secondaryCommanderId === hero.id))) fail('That commander already serves on another march.');
      ensureHero(p, hero.id); a.secondaryCommanderId = hero.id; a.nextActive = 'primary'; a.health = Math.min(a.health, world.stats(a).maxHealth); return true;
    }
    case 'unpair-commander': {
      world.requireHome(a); a.secondaryCommanderId = ''; a.nextActive = 'primary'; a.health = Math.min(a.health, world.stats(a).maxHealth); return true;
    }
    case 'configure-march': {
      world.requireHome(a);
      if ((a.troops + a.mythic) > 0 && a.health + 0.001 < world.stats(a).maxHealth) fail('Recover fully at home before assembling a different formation.');
      const chosen = selection(c, fail);
      withinMarchShare(p, chosen.troops, fail, c.targetId || a.commanderId);
      if (!readyFor(p, a, chosen)) fail('Not enough ready reserves of that troop type.');
      const commanderId = c.targetId || a.commanderId;
      if (commanderId === a.secondaryCommanderId) fail('Unpair this companion before assigning them as primary.');
      if (!p.ownedCommanders.includes(commanderId) || armyList(p).some(other => other.id !== a.id && (other.commanderId === commanderId || other.secondaryCommanderId === commanderId))) fail('Choose a recruited commander who is not leading another march.');
      transfer(p, a, chosen); ensureHero(p, commanderId); a.commanderId = commanderId; a.nextActive = 'primary';
      a.health = world.stats(a).maxHealth; a.rage = 0; a.shield = 0; a.shieldTime = 0; a.state = 'Idle'; return true;
    }
    case 'reinforce': {
      world.requireHome(a);
      if (!a.commanderId || (a.troops + a.mythic) < 1) fail('Form a march before reinforcing.');
      if (!p.reserveTroops && !p.reserveMythic) fail('No reserves are ready.');
      const cap = marchTroopCap(p,a.commanderId), room = Math.max(0, cap - a.troops);
      if (room === 0 && p.reserveTroops > 0 && !p.reserveMythic) fail(`This march already holds ${cap} mortal troops.`);
      const oldMax = world.stats(a).maxHealth;
      let left = room;
      for (const t of TROOP_TYPES) {
        const take = Math.min(left, countOf(p.reserveUnits, t.id));
        if (!take) continue;
        changeUnits(a.units, t.id, take); changeUnits(p.reserveUnits, t.id, -take); left -= take;
      }
      a.troops = unitTotal(a.units); p.reserveTroops = unitTotal(p.reserveUnits);
      a.mythic += p.reserveMythic; p.reserveMythic = 0;
      a.health = Math.min(world.stats(a).maxHealth, a.health + world.stats(a).maxHealth - oldMax); return true;
    }
    case 'disband-march':
      world.requireHome(a);
      if (a.deployed) fail('Recall the march home before dissolving it.');
      if (a.health > 0 && a.health + 0.001 < world.stats(a).maxHealth) fail('Recover fully at home before returning this march to reserves.');
      for (const t of TROOP_TYPES) changeUnits(p.reserveUnits,t.id,countOf(a.units,t.id));
      p.reserveTroops = unitTotal(p.reserveUnits); p.reserveMythic += a.mythic;
      a.units = emptyUnits(); a.troops = 0; a.mythic = 0; a.commanderId = ''; a.secondaryCommanderId = ''; a.equippedRelic = '';
      a.deployed = false; a.state = 'Home'; a.health = 0; a.rage = 0; a.shield = 0; a.shieldTime = 0;
      if (a.id !== p.id) p.marches = p.marches.filter(other => other.id !== a.id); return true;
    case 'unequip-relic':
      world.requireHome(a); a.equippedRelic = ''; a.health = Math.min(a.health, world.stats(a).maxHealth); return true;
    case 'equip-relic':
      world.requireHome(a); if (!p.ownedRelics.includes(c.targetId)) fail('Craft this relic first.');
      if (armyList(p).some(other => other.id !== a.id && other.equippedRelic === c.targetId)) fail('That relic is equipped by another march.');
      a.equippedRelic = c.targetId; a.health = Math.min(a.health, world.stats(a).maxHealth); return true;
    case 'flag': {
      if (!p.allianceId) fail('Join an alliance first.');
      if (!['Leader','Officer'].includes(allianceRole(world,p))) fail('Only alliance leaders and officers can build beacons.');
      if (!point(c) || !world.canEnter(p, c) || dist(a, c) > TERRITORY_RULES.placeRadius) fail(`Place a beacon within ${TERRITORY_RULES.placeRadius} units of the selected march in an accessible province.`);
      requireRoute(c);
      const flags = world.flags.filter(f => f.allianceId === p.allianceId);
      if (flags.length >= TERRITORY_RULES.beaconLimit) fail('Alliance beacon limit reached.');
      if (world.flags.some(f => dist(f, c) < TERRITORY_RULES.beaconSpacing)) fail('Too close to another beacon.');
      const hasRoot = flags.some(f=>f.isRoot);
      if (!hasRoot) {
        if (world.alliances.get(p.allianceId).leaderId !== p.id || dist({ x: p.homeX, z: p.homeZ }, c) > TERRITORY_RULES.rootRadius) fail('The leader must place the first beacon near their city.');
      } else if (!flags.some(f => f.connected && f.buildRemaining <= 0 && dist(f, c) <= TERRITORY_RULES.linkRadius)) fail(`Beacons must connect within ${TERRITORY_RULES.linkRadius} units of alliance territory.`);
      if (world.flags.some(f => f.allianceId !== p.allianceId && dist(f, c) < TERRITORY_RULES.enemyGap)) fail('Enemy territory blocks this location.');
      world.spend(p, { wood: 60, gold: 20 }); const beacon = { id: randomUUID(), allianceId: p.allianceId, x: c.x, z: c.z, builderId: p.id }; initializeFortification(beacon, hasRoot ? 'flag' : 'fort',world); beacon.buildRemaining = hasRoot ? 10 : 30; beacon.isRoot = !hasRoot; world.flags.push(beacon); return true;
    }
    case 'capture': {
      const site = world.sites.find(s => s.id === c.targetId);
      if (!site || !p.allianceId) fail('Join an alliance to capture a site.');
      if (!siteIsOpen(world,site.id)) fail('This sacred site is sealed until its kingdom milestone opens.');
      if (site.allianceId && site.allianceId !== p.allianceId) fail('An enemy-held site must be defeated with a rally.');
      requireRoute(site);
      if (!territoryNear(world, p.allianceId, site)) fail(`Extend alliance beacons to within ${TERRITORY_RULES.supplyRadius} units of this site.`);
      a.target = { type: 'capture', id: site.id }; break;
    }
  }
  a.state = ({ move: 'Marching', attack: 'Attacking', gather: 'Gathering', capture: 'Capturing' })[c.type]; return true;
}
const denyPreview = (message) => ({ authorized: false, message, route: [] });
export function previewMarch(world, p, query) {
  const type = query?.type;
  const asked = { ...query, x: Number(query?.x), z: Number(query?.z) };
  if (type === 'scout') {
    const scout = asked.targetId ? p.scouts.find(s => s.id === asked.targetId) : null;
    if (asked.targetId && !scout) return denyPreview('That scout mission is no longer active.');
    const actor = scout || { ownerId: p.id, x: p.homeX, z: p.homeZ };
    if (!point(asked)) return denyPreview('Choose a scouting destination inside the map bounds.');
    const path = scoutRoute(world, actor, asked);
    if (!path) return denyPreview(scout ? 'No open route from this scout to that destination.' : 'No open route from this city to the scouting destination.');
    return { authorized: true, message: 'Scouts follow the physical route. Military marches still need an authorized gate.', route: path };
  }
  const a = armyList(p).find(march => march.id === (asked.marchId || p.id));
  if (!a) return denyPreview('That march does not belong to your city.');
  if ((a.troops + a.mythic) > 0 && (a.health <= 0 || a.recovery > 0)) return denyPreview('This army is recovering at home.');
  if(!a.deployed&&activeMarches(p).length>=age(p).marches)return denyPreview('All deployment slots are in use. Return a march first.');
  let destination = null;
  if (type === 'move') {
    if (!point(asked)) return denyPreview(`Destination must be inside the map (1–${WORLD_SIZE - 1}).`);
    destination = { x: asked.x, z: asked.z };
  } else if (type === 'attack') {
    const camp = world.camps.find(e => e.id === asked.targetId);
    const searched = camp && hasSearchPin(p,camp);
    const seen = camp && camp.spawned !== false && (visible(world, p, camp) || searched);
    const known = seen || (camp && terrainExplored(p, camp)) ? camp : p.discovery.find(r => r.kind === 'camps' && r.value.id === asked.targetId)?.value;
    if (!camp || !known || (seen && camp.health <= 0)) return denyPreview('Camp unavailable or behind a locked gate.');
    if (p.numericVersion === 1) { const reason = forsakenReason(world, p, known); if (reason) return denyPreview(reason); }
    destination = known;
  } else if (type === 'gather') {
    const node = world.nodes.find(n => n.id === asked.targetId);
    if (!node || (!visible(world, p, node) && !terrainExplored(p, node) && !p.discovery.some(r => r.kind === 'nodes' && r.value.id === node.id))) return denyPreview('Resource unavailable.');
    destination = node;
  } else if (type === 'capture') {
    const site = world.sites.find(s => s.id === asked.targetId);
    if (!site || !p.allianceId) return denyPreview('Join an alliance to capture a site.');
    if (!siteIsOpen(world, site.id)) return denyPreview('This sacred site is sealed until its kingdom milestone opens.');
    if (site.allianceId && site.allianceId !== p.allianceId) return denyPreview('An enemy-held site must be defeated with a rally.');
    if (!territoryNear(world, p.allianceId, site)) return denyPreview(`Extend alliance beacons to within ${TERRITORY_RULES.supplyRadius} units of this site.`);
    destination = site;
  } else return denyPreview('Choose a march, attack, gather, capture or scout preview.');
  const path = route(world, a, destination);
  if (!path) {
    if (type === 'move' && point(destination)) {
      const scoutPath = scoutRoute(world, { ownerId: p.id, x: p.homeX, z: p.homeZ }, destination);
      if (scoutPath) return denyPreview('No authorized gate route from this march to that destination. A scout can still survey it. Scouting follows the physical route and spends no action points.');
      return denyPreview('No authorized gate route from this march to that destination. No open scout route from this city either.');
    }
    return denyPreview('No authorized gate route from this march to that destination.');
  }
  return { authorized: true, message: destination.kind === 'gate' ? 'Authorized approach. This pass opens only its own corridor.' : 'Authorized route from the selected march.', route: path };
}
