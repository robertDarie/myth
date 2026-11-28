import { createGameServer as productionServer } from '../http.mjs';
import { KingdomDatabase as ProductionDatabase } from '../database.mjs';
import { WorldStore as ProductionStore } from '../storage.mjs';
import { emptyUnits } from '../troops.mjs';
function formLegacyStarter(world, session, resumeToken) {
  if (resumeToken && world.sessions.has(resumeToken)) return session;
  const p = world.authenticate(session.token);
  if (!p.commanderId && p.reserveTroops > 0) {
    const troops = p.reserveTroops;
    p.commanderId = 'captain';
    p.units = { ...emptyUnits(), infantry: troops };
    p.troops = troops;
    p.reserveUnits = emptyUnits();
    p.reserveTroops = 0;
    p.health = world.stats(p).maxHealth;
    p.state = 'Idle';
    p.deployed = false;
  }
  return session;
}
export const createGameServer=(options={})=>{
  const app=productionServer({numericVersion:0,...options});
  const join=app.world.join.bind(app.world);
  app.world.join=(name,civilization='greek',resumeToken='')=>formLegacyStarter(app.world,join(name,civilization,resumeToken),resumeToken);
  return app;
};
export class KingdomDatabase extends ProductionDatabase {constructor(path,options={}){super(path,{numericVersion:0,...options});}}
export class WorldStore extends ProductionStore {constructor(path,warn){super(path,warn,0);}}

export { backupKingdom } from '../database.mjs';
import { createRealmHost as productionRealmHost } from '../realms.mjs';
export const createRealmHost=(options)=>productionRealmHost({...options,realms:options.realms.map(spec=>({...spec,numericVersion:0}))});

import { openRealm as productionOpenRealm } from '../realms.mjs';
export const openRealm=spec=>productionOpenRealm({...spec,numericVersion:0});
