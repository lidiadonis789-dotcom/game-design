using UnityEngine;

namespace CountyMystery.UI
{
    internal static class ChapterOne
    {
        internal const string Art = "ChapterOne/";
        internal enum Voice
        {
            Narration, XiaoMing, Thought, XiaoGang, Shopkeeper, Officer, LivingRoom,
            ClassmateA, ClassmateB, ClassMonitor, FrontDesk, XiangQing, XiangQingCorridor, XuLi,
            ClassmateACorridor, ClassmateBCorridor, BellyGhost, XiangQingStairs,
            BreakfastVendor, ShopkeeperOutside, XiangQingDoor, XiangQingKitchen, NearbyTeacher,
            EquipmentPupil, Pupil, News, SchoolNurse, Letter,
            Father, FatherDoor, FatherKitchen, OfficerInside, Police, XiaoGangInside, ShopkeeperInside, EndingTitle
        }
        internal enum Motion
        {
            None, Look, Step, Stumble, FriendStumble, Retreat, Run, RightLurch, RightRecoil, RightHop, ScreenShake, ScreenJolt
        }

        internal sealed class Decision
        {
            public readonly string First;
            public readonly string Second;
            public readonly bool ContinueWithSecond;

            public Decision(string first, string second = null, bool continueWithSecond = false)
            {
                First = first;
                Second = second;
                ContinueWithSecond = continueWithSecond;
            }
        }

        internal readonly struct Beat
        {
            public readonly Voice Voice;
            public readonly string Text;
            public readonly string Sound;
            public readonly Motion Motion;
            public readonly Decision Decision;
            public readonly CodexCue Codex;

            public Beat(Voice voice, string text, string sound = null, Motion motion = Motion.None,
                Decision decision = null, CodexCue codex = CodexCue.None)
            {
                Voice = voice;
                Text = text;
                Sound = sound;
                Motion = motion;
                Decision = decision;
                Codex = codex;
            }
        }

        internal sealed class Shot
        {
            public readonly string Place;
            public readonly string Background;
            public readonly string LeftPortrait;
            public readonly string RightPortrait;
            public readonly Color Grade;
            public readonly Rect? RightReflection;
            public readonly Beat[] Beats;

            public Shot(string place, string background, string leftPortrait, string rightPortrait, Color grade, params Beat[] beats)
                : this(place, background, leftPortrait, rightPortrait, grade, null, beats)
            {
            }

            public Shot(string place, string background, string leftPortrait, string rightPortrait, Color grade,
                Rect? rightReflection, params Beat[] beats)
            {
                Place = place;
                Background = background;
                LeftPortrait = leftPortrait;
                RightPortrait = rightPortrait;
                Grade = grade;
                RightReflection = rightReflection;
                Beats = beats;
            }
        }

        internal sealed class Node
        {
            public readonly string Id;
            public readonly string Title;
            public readonly string Time;
            public readonly string Summary;
            public readonly string Thumbnail;
            public readonly Shot[] Shots;

            public Node(string id, string title, string time, string summary, string thumbnail, params Shot[] shots)
            {
                Id = id;
                Title = title;
                Time = time;
                Summary = summary;
                Thumbnail = thumbnail;
                Shots = shots;
            }
        }

        private const string Ming = "XiaoMing";
        private static readonly Color Day = Color.white;
        private static readonly Color Dusk = new Color(.79f, .63f, .57f);
        private static readonly Color Night = new Color(.38f, .44f, .62f);
        private static readonly Color DimInterior = new Color(.73f, .78f, .92f);

        internal static readonly Node[] Nodes =
        {
            new Node("1-1", "公园与黑猫", "周日下午至傍晚",
                "小刚还在公园等我。等跳完格子，我再去杂货店看看。", "Park",
                new Shot("去公园的路上 · 周日下午", "ShopStreet", Ming, null, Day,
                    new Beat(Voice.Narration, "小卖部里面传来小孩子吵闹的声音。我看了看零食货架。", motion: Motion.Look, codex: CodexCue.ShopStreet),
                    new Beat(Voice.Thought, "身上还有点零花钱，晚些时候回来买点零食吧。"),
                    new Beat(Voice.Thought, "小刚还在公园等我，我得走快点儿。", "Footsteps", Motion.Step)),
                new Shot("公园 · 周日下午", "Park", Ming, "XiaoGang", Day,
                    new Beat(Voice.XiaoGang, "小明！看脚底下！", codex: CodexCue.ParkMeeting),
                    new Beat(Voice.Narration, "我赶紧把脚收回来。一道白线就在鞋尖前面。", motion: Motion.Retreat),
                    new Beat(Voice.XiaoGang, "你来得正好。我刚画完。你看，第八格特地画大了，跳过去就能坐着歇。"),
                    new Beat(Voice.XiaoMing, "我来晚了吗？"),
                    new Beat(Voice.XiaoGang, "我也刚到。你先来，石子扔第一格。"),
                    new Beat(Voice.Narration, "我接过石子，石子落在格子中间。跳到第五格时，我晃了一下，另一只脚也落了地。", "Footsteps", Motion.Stumble),
                    new Beat(Voice.XiaoGang, "我可看见了啊。换我。"),
                    new Beat(Voice.Narration, "我把石子捡起来递给小刚。"),
                    new Beat(Voice.Narration, "小刚跳到第七格，脚还没站稳，就一屁股坐进了第八格。", "Thud", Motion.FriendStumble),
                    new Beat(Voice.XiaoGang, "到了。你也来坐，我给你留半边。"),
                    new Beat(Voice.Narration, "那半边还没我两只鞋宽。我在格子外头坐下，挨着小刚。过了一会儿，小刚把腿往回收了收，我就挪进去一点。")),
                new Shot("公园 · 傍晚", "Park", Ming, "XiaoGang", Dusk,
                    new Beat(Voice.Narration, "树影慢慢爬过白线。小刚拍了拍裤子，站起来。"),
                    new Beat(Voice.XiaoGang, "我得回去了。明天放学还来吗？"),
                    new Beat(Voice.XiaoMing, "嗯。"),
                    new Beat(Voice.XiaoGang, "那石子就放这儿。你先到了就先玩。")),
                new Shot("杂货店 · 傍晚", "ShopStreet", Ming, "Shopkeeper", Dusk,
                    new Beat(Voice.Narration, "我回到杂货店。店主正忙着搬货。", codex: CodexCue.Shopkeeper),
                    new Beat(Voice.XiaoMing, "火腿肠几块钱？"),
                    new Beat(Voice.Shopkeeper, "一块。"),
                    new Beat(Voice.XiaoMing, "钱放柜台上了。"),
                    new Beat(Voice.Narration, "我坐在门口的台阶上剥包装，听见底下轻轻响了一声。低头一看，有只黑猫，两只前爪已经伸出来了。", "Scrape", Motion.Look)),
                new Shot("杂货店门口 · 傍晚", "BlackCatCG", null, null, Day,
                    new Beat(Voice.Narration, "我把火腿肠递过去一点。黑猫往后一缩，我也把手收了回来。"),
                    new Beat(Voice.XiaoMing, "……给你。"),
                    new Beat(Voice.Narration, "我掰下半根，搁在台阶边，往旁边挪了挪。等我咬了第一口，黑猫才探出头，把那半根叼回台阶底下。", codex: CodexCue.CatEncounter),
                    new Beat(Voice.Narration, "我低头看看手里这截。好像掰短了一点。")),
                new Shot("杂货店 · 入夜", "ShopStreetNight", Ming, null, Day,
                    new Beat(Voice.Narration, "店主把门口最后一只空箱也搬了进去。我把包装塞进兜里，起身往家走。", "Footsteps", Motion.Step)),
                new Shot("巷口 · 入夜", "AlleyMouth", Ming, null, Day,
                    new Beat(Voice.Narration, "里面传来一声闷响。我停住了脚。", "Thud"))),

            new Node("1-2", "小巷目击", "周日夜里",
                "巷口的路灯照不到里面。我听见黑暗里又响了一下。", "AlleyMouth",
                new Shot("小巷 · 周日夜里", "AlleyMouth", Ming, null, Day,
                    new Beat(Voice.Narration, "巷子里又响了一下，像鞋底在地上蹭。", "Scrape"),
                    new Beat(Voice.Thought, "有人摔倒了吗？"),
                    new Beat(Voice.Narration, "我往里探了探头。墙边蹲着一个人，穿棕色皮衣。那人脚边还躺着一个女人，一只鞋掉在旁边。", motion: Motion.Look, codex: CodexCue.AlleyWitness)),
                new Shot("巷子深处", "AlleyCG", null, null, Day,
                    new Beat(Voice.Narration, "女人的手在地上撑了一下。穿皮衣的人抬起胳膊，刀尖闪了一下。")),
                new Shot("巷子深处", null, null, null, Day,
                    new Beat(Voice.Narration, "一声短促的抽气声。女人的手松开了。我差点叫出声，赶紧捂住嘴。", "Breath")),
                new Shot("小巷 · 周日夜里", "AlleyMouth", Ming, null, Day,
                    new Beat(Voice.Thought, "……我得赶紧离开这里。"),
                    new Beat(Voice.Narration, "我往后退了半步。鞋底碾到一颗碎石，碎石滚出去，撞在墙根。", "Pebble", Motion.Retreat),
                    new Beat(Voice.Narration, "穿皮衣的人停了一下，转过头。脸还在暗处。"),
                    new Beat(Voice.Narration, "巷子里响起一声鞋底落地的声音，接着又是一声。那人站起来，朝我这边走了。我转身就跑。", "Footsteps", Motion.Run)),
                new Shot("街边小路", "ShopStreetNight", Ming, null, Day,
                    new Beat(Voice.Narration, "身后的脚步声越来越近。小卖部里还亮着灯。我跑过门口时往里看了一眼，柜台后面没人。", "Chase", Motion.Run),
                    new Beat(Voice.Thought, "前面能拐进去。"),
                    new Beat(Voice.Narration, "鞋尖擦过地面。我扶了一下墙，钻进两栋楼之间的小路。白天去公园的时候，我也从这儿走。", "Thud", Motion.Stumble)),
                new Shot("两栋楼之间", "ApartmentEntry", Ming, null, Night,
                    new Beat(Voice.Narration, "一楼有人在看电视。我跑过亮着灯的窗户，在楼的另一头贴墙停下。", "Footsteps"),
                    new Beat(Voice.Narration, "我把嘴闭紧，用鼻子喘气。刚才那串脚步声追到路口，停住了。"),
                    new Beat(Voice.Narration, "脚步声转向楼梯口，渐渐远去。我等了一会儿，才从楼的另一头绕回大路。", "FootstepsAway")),
                new Shot("街边大路", "ShopStreetNight", Ming, null, Day,
                    new Beat(Voice.Narration, "远处亮着一块派出所的指示牌。一辆自行车经过，响了一下车铃。", "Bicycle"),
                    new Beat(Voice.Thought, "那个阿姨还在地上。"),
                    new Beat(Voice.Thought, "得叫警察去看看。", "Chase", Motion.Run))),

            new Node("1-3", "报案之后", "周日夜里",
                "值班室还亮着灯。我推开门，想把巷子里的事告诉警察。", "PoliceOffice",
                new Shot("派出所 · 周日夜里", "PoliceOffice", Ming, "Officer", Day,
                    new Beat(Voice.Narration, "我推门进去，门上的铃铛响了两下。值班民警抬起头。", "DoorBell", codex: CodexCue.PoliceStation),
                    new Beat(Voice.Officer, "小朋友，怎么了？"),
                    new Beat(Voice.Narration, "我扶着桌沿，张了两次嘴，才说出话。"),
                    new Beat(Voice.XiaoMing, "巷子里……有个阿姨倒在地上。"),
                    new Beat(Voice.Officer, "哪条巷子？离这儿远吗？"),
                    new Beat(Voice.XiaoMing, "小卖部旁边。公园旁边那家。"),
                    new Beat(Voice.Officer, "你看见那个阿姨怎么倒下的吗？"),
                    new Beat(Voice.Narration, "我点了一下头，又摇头。"),
                    new Beat(Voice.XiaoMing, "我过去的时候，她已经在地上了。旁边那个人……手里有刀。"),
                    new Beat(Voice.Narration, "值班民警拿起对讲机。按键响了一声。", "Radio"),
                    new Beat(Voice.Officer, "公园往东，杂货店旁边那条巷子。有人倒地，可能有刀伤。请附近的同事先过去看看。", codex: CodexCue.FirstReport),
                    new Beat(Voice.Officer, "那人长什么样，你看清了吗？"),
                    new Beat(Voice.XiaoMing, "没看清。穿棕色的皮衣。"),
                    new Beat(Voice.Officer, "后来往哪边走了？"),
                    new Beat(Voice.XiaoMing, "追了我一段。我躲起来了。"),
                    new Beat(Voice.Officer, "好，你就坐这儿。想得起来多少，就说多少。")),
                new Shot("派出所 · 夜深", "PoliceOffice", Ming, "Officer", new Color(.81f, .85f, .92f),
                    new Beat(Voice.Narration, "过了一会儿，窗外已经黑透了。"),
                    new Beat(Voice.Officer, "已经有人过去了。你家住哪儿？我送你回去。"),
                    new Beat(Voice.XiaoMing, "就在前面那栋楼。")),
                new Shot("居民楼下 · 夜", "ApartmentEntry", Ming, "Officer", Day,
                    new Beat(Voice.Officer, "是这儿吧？"),
                    new Beat(Voice.XiaoMing, "嗯。"),
                    new Beat(Voice.Officer, "行，我看着你上去。要是又想起什么，明天也能来告诉我。"),
                    new Beat(Voice.Narration, "我走上楼，在家门口停下。钥匙碰到锁眼，响了一下。", "Latch", Motion.Step),
                    new Beat(Voice.Thought, "这么晚了，爸爸该回来了。"),
                    new Beat(Voice.Thought, "他要是问我去哪儿了……我就说我去了派出所。")),
                new Shot("家里的玄关", "HomeFoyer", Ming, null, DimInterior,
                    new Beat(Voice.Narration, "钥匙转动。屋里没开灯，客厅传来玻璃瓶轻轻碰到桌脚的声音。", "Bottle", codex: CodexCue.Home),
                    new Beat(Voice.LivingRoom, "几点了？"),
                    new Beat(Voice.Narration, "我的手还搭在门把上。是爸爸平常问我的那句话。"),
                    new Beat(Voice.XiaoMing, "爸……？")),
                new Shot("家里的玄关", "HomeFoyer", Ming, "SmokeGhost", DimInterior,
                    new Beat(Voice.Narration, "客厅里响起椅脚拖动的声音。一道人影站起来，脸仍看不清。", "Scrape"),
                    new Beat(Voice.Narration, "一股烟味扑过来，里头还有酒味。那东西朝我伸手。我往后缩了一下，书包带已经被攥住了。", motion: Motion.Retreat),
                    new Beat(Voice.LivingRoom, "我问你几点了。"),
                    new Beat(Voice.Narration, "我从书包带里抽出胳膊，跑进自己房间。", "Chase", Motion.Run)),
                new Shot("小明的房间", "Bedroom", Ming, null, DimInterior,
                    new Beat(Voice.Narration, "门关上，插销连响两下。门外传来一声重重的拍门声。", "DoorClose"),
                    new Beat(Voice.Narration, "我背抵着门，盯着那截插销。插销动了一下，没滑开。"),
                    new Beat(Voice.Narration, "门外静了几秒。脚步声拖回客厅。玻璃瓶在地上滚了半圈，停住。", "Bottle"),
                    new Beat(Voice.Thought, "刚才那声……明明是爸爸。"),
                    new Beat(Voice.Thought, "可我开门的时候，爸爸在哪儿？"),
                    new Beat(Voice.Narration, "我没敢开灯，也没敢再叫一声。"),
                    new Beat(Voice.Thought, "它是不是已经把爸爸吃掉了？")),
                new Shot("小明的房间", null, null, null, Day,
                    new Beat(Voice.Narration, "楼下有人关上单元门，响了一声。我的呼吸停了半拍。", "Thud")))
        };
    }
}
