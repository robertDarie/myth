// Read-only replay of immutable prior source into an ignored archive directory.
// This is not a checkout/worktree and never reads a real user's kingdom save.
import assert from 'node:assert/strict';
import {execFileSync} from 'node:child_process';
import {mkdirSync,writeFileSync} from 'node:fs';
import {resolve,dirname} from 'node:path';
import {pathToFileURL} from 'node:url';
import {isDeepStrictEqual} from 'node:util';
import {World} from '../server/world.mjs';
const baseline='69c58ea6e55b7bfe0c0cba0c2a0ea096e32a6d81',archive=resolve('work/recovery-a/baseline-source-'+baseline.slice(0,12));
const files=execFileSync('git',['ls-tree','-r','--name-only',baseline,'server'],{encoding:'utf8'}).trim().split(/\r?\n/).filter(p=>/^server\/[^/]+\.(mjs|json)$/.test(p)&&!p.endsWith('.test.mjs'));
assert.ok(files.includes('server/world.mjs'));
for(const name of files){const target=resolve(archive,name);mkdirSync(dirname(target),{recursive:true});writeFileSync(target,execFileSync('git',['show',baseline+':'+name]));}
const {World:OldWorld}=await import(pathToFileURL(resolve(archive,'server/world.mjs')).href);
for(let initial=1;initial<=32;initial++){
 let seed=initial,old;const random=()=>((seed=(1664525*seed+1013904223)>>>0)/2**32),now=()=>Date.UTC(2026,10,17)+Math.floor((old?.time??0)*1000);
 old=new OldWorld({random,now});const session=old.join('Historical migration '+initial),player=old.authenticate(session.token);
 old.command(player,{type:'alliance-create',name:'Historical synthetic '+initial});old.command(player,{type:'building-upgrade',targetId:'citadel'});
 for(let i=0;i<16;i++)old.tick(.25);
 const saved=structuredClone(old.toSave());assert.equal(saved.schema,27);
 const copy=World.fromSave(saved,{now}),next=copy.toSave();assert.equal(next.schema,29);
 // Schema 29 dissolves idle home formations into reserves (Form-at-deploy). Conserve ledgers, not pre-dissolve shells.
 for(let i=0;i<saved.world.players.length;i++){
  const before=saved.world.players[i],after=next.world.players[i];
  const troopSum=player=>(player.troops||0)+(player.reserveTroops||0)+(player.marches||[]).reduce((n,a)=>n+(a.troops||0),0);
  assert.equal(troopSum(after),troopSum(before),'Troop totals survive schema-29 home dissolve for seed'+initial);
  assert.equal(after.gold,before.gold);assert.equal(after.wood,before.wood);assert.equal(after.food,before.food);assert.equal(after.stone,before.stone);
  assert.deepEqual(after.construction,before.construction);assert.deepEqual(after.buildings,before.buildings);
  assert.deepEqual(after.ownedCommanders,before.ownedCommanders);assert.deepEqual(after.inventory,before.inventory);
  assert.equal(after.offline,true);assert.equal(after.nextActive,'primary');assert.equal(after.lastSkillRole,'');
  assert.ok(Array.isArray(after.scouts));
  for(let s=0;s<before.scouts.length;s++)assert.equal(after.scouts[s].autoAssigned,before.scouts[s].autoAssigned??false);
 }
 for(const key of ['sessions','alliances','nodes','camps','flags','strongholds','rallies','garrisons','sieges','kingdom']){const expectedValue=key==='alliances'?saved.world[key].map(a=>({...a,invites:[]})):saved.world[key];assert.ok(isDeepStrictEqual(next.world[key],expectedValue),key+' changed beyond declared empty invitations for seed'+initial);}
 for(const site of saved.world.sites){const actual=next.world.sites.find(s=>s.id===site.id);assert.ok(actual);for(const [key,value]of Object.entries(site))assert.ok(isDeepStrictEqual(actual[key],value),'Existing site '+site.id+'.'+key+' changed');}
 assert.equal(next.world.sites.length,saved.world.sites.length+8);assert.equal(next.world.sites.filter(s=>s.kind==='gate').length,10);
}
const result={baseline,syntheticSaves:32,paidConstructionQueues:32,sourceSchema:27,resultSchema:28,addedPassesPerSave:8,unchanged:'Troop/resource/job/commander ownership ledgers, sessions, alliances, nodes, camps, existing sites, flags, strongholds, rallies, garrisons, sieges and kingdom state; idle home shells dissolve into reserves under schema 29; normal offline presence flag excepted',scope:'Actual baseline-code synthetic saves, not maximum-state fixtures or real user saves; no extra Git worktree'};
mkdirSync(resolve('work/recovery-a'),{recursive:true});writeFileSync(resolve('work/recovery-a/historical-migration.json'),JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify(result));
