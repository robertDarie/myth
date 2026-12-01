#!/usr/bin/env node
/** Migrate playthrough JSON → SQLite, register account, listen for native client. */
import { mkdirSync, writeFileSync, rmSync, existsSync } from 'node:fs';
import { resolve } from 'node:path';
import { createGameServer } from '../server/http.mjs';
import { KingdomDatabase } from '../server/database.mjs';

const ROOT = resolve('work/full-content-playtest');
const OUT = resolve('docs/qa/evidence/full-content-playtest');
const JSON_SAVE = resolve(ROOT, 'world.json');
const DB = resolve(ROOT, 'playtest.sqlite');
const PORT = Number(process.env.PLAYTEST_PORT || 18080);
const USER = 'PlaytestHerald';
const PASS = 'PlaytestHerald!2026';

if (!existsSync(JSON_SAVE)) throw new Error('Missing ' + JSON_SAVE + ' — run scripts/full_content_playthrough.mjs first');
mkdirSync(OUT, { recursive: true });
for (const path of [DB, DB + '-wal', DB + '-shm']) {
  if (existsSync(path)) rmSync(path, { force: true });
}

const store = new KingdomDatabase(DB, { legacyPath: JSON_SAVE });
const app = createGameServer({ databasePath: null, store, kingdomId: 'local' });
await new Promise((resolveListen, reject) => {
  app.server.once('error', reject);
  app.server.listen(PORT, '127.0.0.1', resolveListen);
});
const base = `http://127.0.0.1:${PORT}`;

const health = await (await fetch(base + '/health')).json();
const summary = JSON.parse(await import('node:fs').then(fs => fs.readFileSync(resolve(OUT, 'playthrough-summary.json'), 'utf8')));

// Resume the herald with the saved session token, then protect with an account.
const resume = await (await fetch(base + '/join', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({ name: 'PlaytestHerald', civilization: 'greek', resumeToken: summary.sessionToken })
})).json();
if (!resume.token) throw new Error('Resume failed: ' + JSON.stringify(resume));

const registered = await fetch(base + '/auth/register', {
  method: 'POST',
  headers: { Authorization: 'Bearer ' + resume.token, 'Content-Type': 'application/json' },
  body: JSON.stringify({ username: USER, password: PASS })
});
const account = await registered.json();
if (registered.status !== 201) throw new Error('Register failed: ' + JSON.stringify(account));

const credentials = {
  server: base,
  kingdomId: 'local',
  cityName: 'PlaytestHerald',
  allyCityName: 'PlaytestAlly',
  username: USER,
  password: PASS,
  recoveryCode: account.recoveryCode,
  playerId: account.playerId,
  token: account.token,
  sqlite: DB,
  jsonSave: JSON_SAVE,
  health,
  clientSha: 'b76af0be89808e8d634a18abb153e2a89de80020',
  launcher: 'docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Existing Host 18080.cmd',
  howToLogin: [
    '1. Keep this host process running (or restart with: node scripts/host_full_content_playtest.mjs after the DB exists — delete DB first only if re-migrating).',
    '2. Launch the verified client: docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Existing Host 18080.cmd',
    '   (resolves to dist/WindowsHost18080-b76af0b · SHA b76af0be · client-only → http://127.0.0.1:18080).',
    '   Do NOT use dist/PermanentClearFog20261129 or Start Thrones of Myth.cmd for this kingdom.',
    '3. On the entry screen open Account (or Establish city then Account).',
    '4. Sign in with username PlaytestHerald / password PlaytestHerald!2026',
    '5. Ally city PlaytestAlly is in the same save if you need a second guest resume (use allySessionToken from playthrough-summary.json).'
  ]
};
writeFileSync(resolve(OUT, 'credentials.json'), JSON.stringify(credentials, null, 2));
writeFileSync(resolve(OUT, 'LOGIN.txt'), credentials.howToLogin.join('\n') + `\n\nusername: ${USER}\npassword: ${PASS}\nserver: ${base}\nrecoveryCode: ${account.recoveryCode}\nclientSha: ${credentials.clientSha}\nlauncher: ${credentials.launcher}\n`);

console.log(JSON.stringify({ listening: base, username: USER, password: PASS, recoveryCode: account.recoveryCode, accounts: health.accounts }, null, 2));
console.log('Host running. Ctrl+C stops the kingdom after autosave.');
