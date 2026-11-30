using System;
using System.Collections.Generic;
namespace ThronesOfMyth
{
    public sealed class OpeningCue
    {
        public readonly int Number;
        public readonly string Title,Hint,Guide,Target;
        public OpeningCue(int number,string title,string hint,string guide,string target=""){Number=number;Title=title;Hint=hint;Guide=guide;Target=target;}
    }
    // Optional UI advice, not a second quest ledger. Actual campaign progress remains server-owned.
    // The four advice flags are remembered per profile so a reconnect cannot walk the guide backward.
    public sealed class FirstSessionGuide
    {
        private readonly Func<string,string,bool> load;
        private readonly Action<string,string,bool> save;
        private bool cityViewed,commanderViewed,armyPrepared,outcomeViewed;
        private string profile;
        public FirstSessionGuide(Func<string,string,bool> load=null,Action<string,string,bool> save=null){this.load=load;this.save=save;}
        public bool CityViewed{get=>cityViewed;set=>Assign("city",ref cityViewed,value);}
        public bool CommanderViewed{get=>commanderViewed;set=>Assign("commander",ref commanderViewed,value);}
        public bool ArmyPrepared{get=>armyPrepared;set=>Assign("army",ref armyPrepared,value);}
        public bool OutcomeViewed{get=>outcomeViewed;set=>Assign("outcome",ref outcomeViewed,value);}
        public void Profile(string identity)
        {
            if(profile==identity)return;
            profile=identity;
            cityViewed=Read("city");commanderViewed=Read("commander");armyPrepared=Read("army");outcomeViewed=Read("outcome");
        }
        private bool Read(string flag)=>load!=null&&profile!=null&&load(profile,flag);
        private void Assign(string flag,ref bool field,bool value)
        {
            if(field==value)return;
            field=value;
            if(profile!=null&&save!=null)save(profile,flag,value);
        }
        private static readonly OpeningCue City=new OpeningCue(1,"Discover your city","Open your city and inspect the Citadel of Mortals. That is the only click for this step.","city","citadel");
        private static readonly OpeningCue Meet=new OpeningCue(2,"Meet your Frontier Captain","Open the Hall of Commanders and inspect Rallying Cry. Training comes next.","heroes","captain");
        private static readonly OpeningCue ReferenceMeet=new OpeningCue(2,"Meet your Frontier Captain","Open the Hall of Commanders and inspect Rallying Cry. Then prepare the starting march.","heroes","captain");
        private static readonly OpeningCue ReferencePrepare=new OpeningCue(4,"Form the Captain's march","Search, select Attack, then New Troops. March with 900 ready infantry; extra training is optional.","prepare");
        private static readonly OpeningCue ReferenceFight=new OpeningCue(5,"Challenge Forsaken Lv.1","Find an authorized level-1 Forsaken, then March & attack. Suggested force:900 T1.","combat","opening-level-one");
        private static readonly OpeningCue Train=new OpeningCue(3,"Train five archers","Open the Hall of Spears and train one archer batch for the starting patrol.","training");
        private static readonly OpeningCue Prepare=new OpeningCue(4,"Form a Scout patrol","Form march: Captain, 15 infantry, 5 archers; select the patrol preset, confirm, then pick a destination.","prepare");
        private static readonly OpeningCue Fight=new OpeningCue(5,"Challenge Forsaken Scouts","Find an authorized level-1 Forsaken, then March & attack.","combat","opening-level-one");
        private static readonly OpeningCue Outcome=new OpeningCue(6,"Review your victory","Open the victory report to see the reward and commander progress.","outcome");
        private static readonly OpeningCue Home=new OpeningCue(7,"Return to your civilization","Recall the patrol; its deployment slot clears on arrival.","return");
        private static readonly OpeningCue Build=new OpeningCue(8,"Raise the Citadel","Open the city and upgrade the Citadel of Mortals to advance your first age.","city","citadel");
        public static string ActionLabel(OpeningCue cue, bool compact=false)
        {
            if(cue==null)return compact?"Continue":"Continue campaign";
            switch(cue.Guide)
            {
                case "city":return cue.Number==8?(compact?"Citadel":"Upgrade Citadel"):(compact?"Citadel":"Inspect Citadel");
                case "heroes":return compact?"Captain":"Meet the Captain";
                case "training":return compact?"Train":"Train archers";
                case "prepare":return compact?"Form":"Form march";
                case "combat":return compact?"Fight":"Find Forsaken";
                case "outcome":return compact?"Report":"Review victory";
                case "return":return compact?"Recall":"Recall march";
                default:return compact?"Next":"Show next step";
            }
        }
        public static string CompletionToast(OpeningCue completed, OpeningCue next)
        {
            if(completed==null)return "";
            if(next==null)return completed.Title+" complete.";
            return completed.Title+" complete · next: "+next.Title;
        }
        public static string Operation(OpeningCue cue)
        {
            if(cue==null)return "none";
            switch(cue.Guide)
            {
                case "prepare":return "formation";
                case "outcome":return "reports";
                case "return":return "return";
                case "city":case "heroes":case "training":case "combat":case "temple":case "exploration":case "research":
                case "marches":case "alliance":case "warfare":case "territory":case "gather":case "patrol":return "navigate";
                default:return "unknown";
            }
        }
        public static int Progress(ArmyData city,string id)
        {
            if(city?.journeyCampaign?.chapters==null)return 0;
            foreach(var chapter in city.journeyCampaign.chapters)foreach(var task in chapter.tasks)if(task.id==id)return task.progress;
            return 0;
        }
        public static bool ShowCampaignHandoff(ArmyData city) => city?.journeyCampaign!=null
            &&!city.journeyCampaign.complete&&city.cityLevel>=2&&city.cityLevel<3&&city.kills>0;
        public static int Carried(ArmyData army,string resource)
        {
            var cargo=army?.cargo;if(cargo==null)return 0;
            switch(resource){case "food":return cargo.food;case "wood":return cargo.wood;case "stone":return cargo.stone;case "gold":return cargo.gold;default:return 0;}
        }
        public static ArmyData DeliveryMarch(JourneyTask task,IEnumerable<ArmyData> marches)
        {
            if(task==null||task.guide!="gather"||task.claimed||task.canClaim||task.progress>=task.goal||marches==null)return null;
            foreach(var march in marches)
                if(Carried(march,task.targetId)>=task.goal-task.progress)return march;
            return null;
        }
        public static string GatheringHint(JourneyTask task,IEnumerable<ArmyData> marches)
        {
            if(task?.guide!="gather")return "";
            var delivery=DeliveryMarch(task,marches);
            if(delivery!=null)return delivery.state=="Returning"
                ?"Returning with "+Carried(delivery,task.targetId)+" "+task.targetId+". Progress advances when cargo reaches home."
                :"Deliver the "+Carried(delivery,task.targetId)+" "+task.targetId+" aboard your march. Only cargo brought home counts.";
            return "Gather from a "+task.targetId+" site, then Recall to deliver it. Only delivered cargo counts.";
        }
        // Latest report credit for First Steps / handoff copy. Does not grant rewards; Reports stay the ledger.
        public static string LatestCredit(IEnumerable<CoreReport> reports)
        {
            if(reports==null)return "";
            CoreReport best=null;
            foreach(var report in reports)
            {
                var amounts=report?.resources;if(amounts==null)continue;
                if(amounts.gold+amounts.food+amounts.wood+amounts.stone+amounts.mana+amounts.aether<=0)continue;
                if(best==null||report.time>=best.time)best=report;
            }
            return best==null?"":OutcomeSummary.Credited(best.resources);
        }
        public static string MarchHomeHint(OpeningCue cue,IEnumerable<CoreReport> reports)
        {
            if(cue==null)return "";
            var credit=LatestCredit(reports);
            if(cue.Guide=="outcome")return string.IsNullOrEmpty(credit)?cue.Hint:credit+". Open Reports to confirm, then recall home.";
            if(cue.Guide=="return")return string.IsNullOrEmpty(credit)?cue.Hint:credit+". Recall the patrol; its slot clears on arrival.";
            return cue.Hint??"";
        }
        public static string CampaignContinueHint(JourneyTask task,IEnumerable<ArmyData> marches,IEnumerable<CoreReport> reports)
        {
            var credit=LatestCredit(reports);
            string lead=string.IsNullOrEmpty(credit)?"":credit+". ";
            if(task==null)return lead+"First Steps complete. Open Campaign to choose your next chronicle.";
            if(task.canClaim)return lead+"Objective ready · "+(string.IsNullOrEmpty(task.title)?"Claim your reward":task.title)+". Claim it once, then continue.";
            if(task.guide=="gather")return lead+"Next · "+(string.IsNullOrEmpty(task.title)?"Gather":task.title)+". "+GatheringHint(task,marches);
            return lead+"Next campaign objective · "+(string.IsNullOrEmpty(task.title)?"Continue":task.title)+". Press Continue campaign to open it.";
        }
        public OpeningCue Next(ArmyData city,ArmyData army)
        {
            if(city?.journeyCampaign==null||city.journeyCampaign.complete||city.cityLevel>=3||city.kills>=3||OutcomeViewed&&city.kills>0&&city.cityLevel>=2||army==null)return null;
            float dx=army.x-city.homeX,dz=army.z-city.homeZ;bool home=dx*dx+dz*dz<4;
            var step=Step(city,army,home);
            bool emptyHomeShell=army.commanderId==""&&army.troops+army.mythic==0;
            bool wounded=!emptyHomeShell&&(army.recovery>0||home&&army.maxHealth>0&&army.health<army.maxHealth);
            if(!wounded)return step;
            // Keep the real stage number. Recovery used to report 7, so a wounded early stage looked finished and then fell backward.
            return new OpeningCue(step?.Number??8,"Recover at home","Wait for recovery; city work can continue.","city","citadel");
        }
        private OpeningCue Step(ArmyData city,ArmyData army,bool home)
        {
            if(city.kills>0){if(!OutcomeViewed)return Outcome;if(!home)return Home;return city.cityLevel<2?Build:null;}
            if(!CityViewed&&city.cityLevel==1)return City;
            if(!CommanderViewed&&city.cityLevel==1)return city.numericVersion==1?ReferenceMeet:Meet;
            if(city.numericVersion==1){if(!ArmyPrepared&&home)return ReferencePrepare;return ReferenceFight;}
            int archers=(city.reserveUnits?.Archers??0)+(army.units?.Archers??0);
            if(archers<5)return Train;
            if(!ArmyPrepared&&home)return Prepare;
            return Fight;
        }
    }
}
