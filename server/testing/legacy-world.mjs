import { World as ProductionWorld, GameError } from '../world.mjs';
import { emptyUnits } from '../troops.mjs';
// Explicit old-balance fixtures. Production numeric acceptance imports World directly.
// Production join leaves an empty founding shell; legacy fixtures still expect a Captain march.
export class World extends ProductionWorld {
  static fromSave(data,options={}) {
    const copy=structuredClone(data);if(copy?.world&&copy.world.numericVersion===undefined){copy.world.numericVersion=0;for(const p of copy.world.players??[])p.numericVersion=0;}
    return ProductionWorld.fromSave(copy,options);
  }
  constructor(options={}) { super({numericVersion:0,...options}); }
  join(name, civilization = 'greek', resumeToken = '') {
    const session = super.join(name, civilization, resumeToken);
    if (resumeToken && this.sessions.has(resumeToken)) return session;
    const p = this.authenticate(session.token);
    if (!p.commanderId && p.reserveTroops > 0) {
      const troops = p.reserveTroops;
      p.commanderId = 'captain';
      p.units = { ...emptyUnits(), infantry: troops };
      p.troops = troops;
      p.reserveUnits = emptyUnits();
      p.reserveTroops = 0;
      p.health = this.stats(p).maxHealth;
      p.state = 'Idle';
      p.deployed = false;
    }
    return session;
  }
}
export { GameError };
