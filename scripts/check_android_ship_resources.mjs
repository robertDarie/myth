#!/usr/bin/env node
/**
 * Ensures review-only Meshy kits stay outside Resources so Android player builds
 * do not ship them. Live load paths use Resources.Load("Art/Candidates/...").
 */
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const resources = path.join(root, 'client/Assets/ThronesOfMyth/Resources/Art/Candidates');
const review = path.join(root, 'client/Assets/ThronesOfMyth/ArtCandidates');
const stems = [
  'GreekWorldMapCity',
  'LimestoneRockCluster',
  'ForsakenShelter',
  'HouseOfRenewal',
  'ForgeOfDawn'
];

let failed = 0;
for (const stem of stems) {
  const inResources = fs.existsSync(path.join(resources, stem));
  const inReview = fs.existsSync(path.join(review, stem));
  if (inResources) {
    console.error('FAIL: review-only kit still under Resources:', stem);
    failed++;
  }
  if (!inReview) {
    console.error('FAIL: review-only kit missing from ArtCandidates:', stem);
    failed++;
  } else {
    console.log('OK:', stem, '→ ArtCandidates (not Resources)');
  }
}

const report = path.join(root, 'docs/qa/evidence/android-size/REPORT.md');
if (!fs.existsSync(report)) {
  console.error('FAIL: missing', report);
  failed++;
} else {
  console.log('OK: android-size REPORT.md present');
}

if (failed) {
  console.error('check_android_ship_resources failed:', failed);
  process.exit(1);
}
console.log('check_android_ship_resources passed');
