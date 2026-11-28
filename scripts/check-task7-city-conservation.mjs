// Actual prior source replay plus current production commands; no real saves.
import assert from 'node:assert/strict';
import {execFileSync} from 'node:child_process';
import {mkdirSync,writeFileSync} from 'node:fs';
import {resolve,dirname} from 'node:path';
import {pathToFileURL} from 'node:url';
import {World} from '../server/world.mjs';
import {BUILDINGS} from '../server/city-content.mjs';
import {buildingCard} from '../server/city.mjs';
import {emptyUnits} from '../server/troops.mjs';
const baseline='d9418781cb3a8aca735ad0f42955a2d08b19ad3c';
const archive=resolve('work/task7/baseline-source-'+baseline.slice(0,12));
const files=execFileSync('git',['ls-tree','-r','--name-only',baseline,'server'],{encoding:'utf8'}).trim().split(/\r?\n/).filter(p=>/^server\/[^/]+\.(mjs|json)$/.test(p)&&!p.endsWith('.test.mjs'));
for(const name of files){const file=resolve(archive,name);mkdirSync(dirname(file),{recursive:true});writeFileSync(file,execFileSync('git',['show',baseline+':'+name]));}
const {World:PreviousWorld}=await import(pathToFileURL(resolve(archive,'server/world.mjs')));
const {buildingCard:previousCard}=await import(pathToFileURL(resolve(archive,'server/city.mjs')));
const cargoSum=cargo=>Object.values(cargo||{}).reduce((n,v)=>n+(v||0),0);
const dissolveHome=player=>{
 const next={...player,offline:true,nextActive:'primary',lastSkillRole:'',returnReason:player.returnReason??'',marches:(player.marches||[]).map(a=>({...a,nextActive:'primary',lastSkillRole:''}))};
 const dissolve=a=>{
  if(a.deployed||a.target||cargoSum(a.cargo)>0)return a;
  const reserveUnits={...(next.reserveUnits||emptyUnits())};
  for(const [id,count] of Object.entries(a.units||{}))reserveUnits[id]=(reserveUnits[id]||0)+(count||0);
  next.reserveUnits=reserveUnits;
  next.reserveTroops=Object.values(reserveUnits).reduce((n,v)=>n+(v||0),0);
  next.reserveMythic=(next.reserveMythic||0)+(a.mythic||0);
  return {...a,units:emptyUnits(),troops:0,mythic:0,commanderId:'',secondaryCommanderId:'',equippedRelic:'',deployed:false,gatherClock:0,recovery:0,health:0,rage:0,shield:0,shieldTime:0,state:'Home',returnReason:'',x:next.homeX,z:next.homeZ,nextActive:'primary',lastSkillRole:''};
 };
 const primary=dissolve(next);
 Object.assign(next,{units:primary.units,troops:primary.troops,mythic:primary.mythic,commanderId:primary.commanderId,secondaryCommanderId:primary.secondaryCommanderId,equippedRelic:primary.equippedRelic,deployed:primary.deployed,gatherClock:primary.gatherClock,recovery:primary.recovery,health:primary.health,rage:primary.rage,shield:primary.shield,shieldTime:primary.shieldTime,state:primary.state,returnReason:primary.returnReason,x:primary.x,z:primary.z});
 next.marches=next.marches.map(dissolve).filter(a=>a.deployed||a.target||cargoSum(a.cargo)>0||(a.troops+a.mythic)>0||a.commanderId);
 return next;
};
let fullCardComparisons=0;
for(let initial=1;initial<=8;initial++){
 let seed=initial,old;const random=()=>((seed=(1664525*seed+1013904223)>>>0)/2**32),now=()=>Date.UTC(2026,10,18)+Math.floor((old?.time??0)*1000);
 old=new PreviousWorld({random,now});const s=old.join('Task7 historical '+initial),p=old.authenticate(s.token);
 old.command(p,{type:'upgrade'});for(let i=0;i<8;i++)old.tick(.25);
 const saved=old.toSave(),current=World.fromSave(saved,{now}),copy=current.authenticate(s.token);
 assert.deepEqual(current.toSave().world.players,saved.world.players.map(dissolveHome), 'All earned player state and paid jobs must survive; only explicitly declared new cast-state defaults and schema-29 home-formation dissolve added');
 // Explicit boundary fixtures, not legitimate progression evidence.
 for(const level of [1,2,3,4,5])for(const masonry of [0,1,2,3]){
  const fixture=structuredClone(p);fixture.cityLevel=level;fixture.technologies.masonry=masonry;
  for(const b of BUILDINGS){const prior=previousCard(fixture,b),actual=buildingCard(fixture,b);if(b.id==='scoutcamp'){assert.match(actual.description,/every reachable unexplored sector/);prior.description=actual.description;}assert.deepEqual(actual,prior);fullCardComparisons++;}
 }
 assert.deepEqual(copy.construction,p.construction);
}
// Genuine fresh legacy-rule progression. No direct level/resource assignments.
let w;const now=()=>Date.UTC(2026,10,18)+Math.floor((w?.time??0)*1000);
w=new World({random:()=>.1,now});const s=w.join('Task7 legal legacy'),p=w.authenticate(s.token),actions=[];
for(let tick=0;tick<160000&&p.cityLevel<5;tick++){
 if(!p.construction&&!p.secondConstruction){
  const cards=BUILDINGS.map(b=>buildingCard(p,b));
  const card=cards.find(b=>b.id==='citadel'&&b.canUpgrade)??cards.find(b=>b.canUpgrade);
  if(card){
   const before=Object.fromEntries(['food','wood','stone','gold','mana'].map(k=>[k,p[k]]));
   w.command(p,{type:'building-upgrade',targetId:card.id});
   for(const [k,v]of Object.entries(card.nextCost))assert.equal(p[k],before[k]-v);
   actions.push({building:card.id,from:card.level,to:card.level+1,cost:card.nextCost,seconds:card.nextDuration});
  }
 }
 w.tick(.25);
}
assert.equal(p.cityLevel,5,'Unchanged legacy path must still reach its existing maximum');
const restored=World.fromSave(w.toSave(),{now}),copy=restored.authenticate(s.token);
for(const k of ['cityLevel','buildings','technologies','units','ownedCommanders','inventory','ownedRelics','ownedArmaments','construction','research'])assert.deepEqual(copy[k],p[k],k);
const result={checked:'2026-11-18',baseline,syntheticHistoricalSaves:8,fullCardComparisons,clock:'Production World.tick(.25), injectable wall clock follows simulated time',freshLegacyCommands:actions.length,freshLegacySeconds:w.time,legacyFinalCitadel:p.cityLevel,newReference25:'NOT ACTIVATED; complete version-bound data still unresolved',native:'NOT TESTED',actions};
mkdirSync('work/task7',{recursive:true});writeFileSync('work/task7/city-conservation.json',JSON.stringify(result,null,2)+'\n');
console.log(JSON.stringify({...result,actions:undefined}));
// Reusable disposable, legitimately earned legacy save for mixed-profile QA.
export {w as earnedLegacyWorld,s as earnedLegacySession};
