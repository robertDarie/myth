import { emptyUnits, unitTotal } from '../troops.mjs';
/** Shared test helper: empty founding shells need a formed army before field orders. */
export function formMarch(w, p, hero = 'captain') {
  if (p.commanderId && (p.troops + p.mythic) > 0 && p.health > 0) return p;
  const units = { ...emptyUnits(), ...(p.reserveUnits || {}) };
  const troops = unitTotal(units);
  if (troops + (p.reserveMythic || 0) < 1) {
    units.infantry = 1;
  }
  const targetId = p.ownedCommanders.includes(hero) ? hero : (p.ownedCommanders[0] || 'captain');
  w.command(p, {
    type: 'deploy-march',
    targetId,
    troops: unitTotal(units) || 1,
    units: unitTotal(units) ? units : { infantry: 1, archers: 0, cavalry: 0 },
    mythic: p.reserveMythic || 0,
  });
  return p;
}
