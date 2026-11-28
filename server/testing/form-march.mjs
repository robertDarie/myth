/** Shared test helper: empty founding shells need a formed army before field orders. */
export function formMarch(w, p, hero = 'captain') {
  if (p.commanderId && (p.troops + p.mythic) > 0 && p.health > 0) return p;
  const troops = Math.max(1, p.reserveTroops || 1);
  w.command(p, {
    type: 'deploy-march',
    targetId: hero,
    troops,
    units: { infantry: troops, archers: 0, cavalry: 0 },
    mythic: p.reserveMythic || 0,
  });
  return p;
}
