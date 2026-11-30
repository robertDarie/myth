using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
namespace ThronesOfMyth
{
    public sealed partial class PrototypeClient
    {
        [Serializable] private sealed class PendingOrder { public string key,body,playerId,server,kingdom; }
        private PendingOrder pendingOrder;
        private string loadedOrderProfile="";
        private static string OrderProfile(string server,string kingdom,string player) => "ThronesOfMyth.pending."+server.TrimEnd('/')+"."+(string.IsNullOrEmpty(kingdom)?"local":kingdom)+"."+player;
        private static string LegacyOrderProfile(string server,string player) => "ThronesOfMyth.pending."+server.TrimEnd('/')+"."+player;
        private bool SavePendingOrder(PendingOrder order)
        {
            try { if(string.IsNullOrEmpty(order.kingdom))order.kingdom="local"; PlayerPrefs.SetString(OrderProfile(order.server,order.kingdom,order.playerId),JsonUtility.ToJson(order));PlayerPrefs.Save();return true; }
            catch { status="The order could not be retained on this device. It has not been sent.";return false; }
        }
        private void RestorePendingOrder()
        {
            string profile=OrderProfile(serverUrl,ActiveKingdomId,playerId);if(loadedOrderProfile==profile)return;loadedOrderProfile=profile;
            string saved=PlayerPrefs.GetString(profile,"");
            if(string.IsNullOrEmpty(saved)&&ActiveKingdomId=="local"){string legacy=PlayerPrefs.GetString(LegacyOrderProfile(serverUrl,playerId),"");if(!string.IsNullOrEmpty(legacy)){PlayerPrefs.SetString(profile,legacy);PlayerPrefs.DeleteKey(LegacyOrderProfile(serverUrl,playerId));PlayerPrefs.Save();saved=legacy;}}
            if(string.IsNullOrEmpty(saved))return;
            try
            {
                var order=JsonUtility.FromJson<PendingOrder>(saved);
                if(order==null||order.playerId!=playerId||order.server.TrimEnd('/')!=serverUrl.TrimEnd('/')||(!string.IsNullOrEmpty(order.kingdom)&&order.kingdom!=ActiveKingdomId)||string.IsNullOrEmpty(order.key)||string.IsNullOrEmpty(order.body))throw new InvalidOperationException();
                if(string.IsNullOrEmpty(order.kingdom))order.kingdom=ActiveKingdomId;
                pendingOrder=order;status="A previous order needs confirmation. Retry it safely before issuing another.";
            }
            catch { pendingOrder=new PendingOrder{key="",body="",playerId=playerId,server=serverUrl,kingdom=ActiveKingdomId};status="The previous order record could not be read. Check your city, then clear the unreadable record in Settings."; }
        }
        private void ClearPendingOrder(PendingOrder order)
        {
            if(order==null)return;
            PlayerPrefs.DeleteKey(OrderProfile(order.server,order.kingdom,order.playerId));PlayerPrefs.Save();
            if(ReferenceEquals(pendingOrder,order))pendingOrder=null;
        }
        private IEnumerator RetryPendingOrder()
        {
            if(processing||pendingOrder==null||string.IsNullOrEmpty(pendingOrder.key))yield break;
            processing=true;
            var order=pendingOrder;
            yield return TransmitOrder(JsonUtility.FromJson<GameCommand>(order.body),order.body,order);
            processing=false;
        }
        private IEnumerator TransmitOrder(GameCommand command,string body,PendingOrder retained)
        {
            string originPlayer=playerId,originServer=serverUrl;
            string claimReward=ClaimRewardPreview(command);
            int attempts=retained==null?1:2;
            for(int attempt=0;attempt<attempts;attempt++)
            {
                bool retry=false;
                using(var request=Request("/command","POST",body))
                {
                    if(retained!=null)request.SetRequestHeader("Idempotency-Key",retained.key);
                    yield return request.SendWebRequest();
                    bool success=request.result==UnityWebRequest.Result.Success;
                    bool rejected=MarchJourney.DefinitiveRejection(request.responseCode);
                    if(retained!=null&&(success||rejected))ClearPendingOrder(retained);
                    status=success?OrderFeedback(command):DescribeError(request);lastOrderFailed=!success;orderNoticeAt=Time.unscaledTime;
                    if(success&&playerId==originPlayer&&serverUrl==originServer&&me!=null)
                    {
                        OnConfirmedCommand(command);
                        if(command.type=="form-and-send"||command.type=="attack"||command.type=="gather"||command.type=="return"||command.type=="move"){marchPreview=null;marchPreviewKey="";}
                        if(!string.IsNullOrEmpty(claimReward)&&claimedFeedback.Add(command.type+":"+command.targetId+":"+command.period))
                        {status="Reward claimed · "+claimReward;BattlefieldAudio.UiCue("reward");}
                    }
                    if(success&&(command.type=="deploy-march"||command.type=="configure-march"||command.type=="form-and-send")){pendingFormationHero=command.targetId;interfacePage=InterfacePage.World;}
                    if(success&&command.type=="chat-send"&&chatDraft==command.name)chatDraft="";
                    retry=retained!=null&&!success&&(request.result==UnityWebRequest.Result.ConnectionError||request.responseCode>=500)&&attempt+1<attempts&&!string.IsNullOrEmpty(token);
                    if(!success&&rejected&&(command.type=="gather"||command.type=="attack"||command.type=="form-and-send")){string kind=command.type=="form-and-send"?command.orderType:command.type;pendingFindReachable=GuidedTargetRecovery.RetryTask(kind,Array.Find(world.nodes,n=>n.id==(command.type=="form-and-send"?command.jobId:command.targetId))?.resource??referenceGatherResource);OfferFindReachable(kind,status);}
                    toastUntil=Time.unscaledTime+5;
                }
                if(!retry)break;
                status="Confirming the last order with your kingdom…";yield return new WaitForSecondsRealtime(.5f);
            }
            if(retained!=null&&ReferenceEquals(pendingOrder,retained))status="The last order is unconfirmed. Retry safely; its resources will not be charged twice.";
        }
    }
}
