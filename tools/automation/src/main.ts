import { startHub } from "./server.ts";

process.env.MYTH_AUTOMATION_STARTED = new Date().toISOString();
const hub = await startHub();
console.log("Myth Automation Hub");
console.log("Dashboard: http://127.0.0.1:" + hub.port + "/");
console.log("State: " + hub.store.home);
console.log("Overnight mode is off until the owner enables it.");
console.log("The queue does not start until the owner presses Start.");
