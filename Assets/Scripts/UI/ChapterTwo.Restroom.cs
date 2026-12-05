using static CountyMystery.UI.ChapterOne;
using Color = UnityEngine.Color;
using Rect = UnityEngine.Rect;

namespace CountyMystery.UI
{
    internal static partial class ChapterTwo
    {
        private const string Sink = Art + "RestroomSink";
        private const string Restroom = Art + "RestroomDoor";
        private const string Ghost = Art + "PudgyGhost";
        private const string Office = Art + "FacultyOffice";
        private const string Xu = Art + "XuLi";

        internal static readonly Node RestroomHelp = new Node("2-2", "厕所里的求救", "周一上午",
            "下课后，我去洗掉耳朵后面的黏液。水龙头刚关上，镜子里就多了个人影。", Sink,
            new Shot("教学楼厕所 · 周一上午", Sink, Ming, null, Color.white,
                new Beat(Voice.Narration, "我拧开水龙头。外面几个同学追着跑过去，笑声渐渐远了。", Sfx + "RunningTap"),
                new Beat(Voice.Narration, "我掬了点水，往耳朵后面抹。袖口也湿了一块，我拿水搓了搓，拧不干。", Sfx + "RunningTap", codex: CodexCue.Restroom)),
            new Shot("教学楼厕所 · 镜子", Sink, null, Ghost, Color.white, new Rect(.66f, .502f, .18f, .288f),
                new Beat(Voice.Narration, "水龙头关上。镜子里，胖子鬼从门边探了出来。", Sfx + "TapOff")),
            new Shot("教学楼厕所 · 门边", Restroom, Ming, Ghost, Color.white,
                new Beat(Voice.Narration, "我把袖口放下，低头往外走。走到门边，那双鞋也往旁边挪了一步，正好挡在我前面。", "Footsteps"),
                new Beat(Voice.XiaoMing, "……借过一下。"),
                new Beat(Voice.Narration, "胖子鬼往前一晃。我后退，碰到洗手台。", "Thud", Motion.RightLurch),
                new Beat(Voice.Narration, "我没地方再退了。手往后一撑，刚好按在水龙头底下那摊水上。", motion: Motion.Retreat),
                new Beat(Voice.XiangQingCorridor, "走廊上别跑。马上打铃了，先回教室。"),
                new Beat(Voice.Narration, "脚步声经过厕所门口。", "Footsteps"),
                new Beat(Voice.Thought, "是向老师。"),
                new Beat(Voice.Thought, "再不叫，老师就走了。", decision: new Decision("求救")),
                new Beat(Voice.XiaoMing, "向老师……", motion: Motion.Look),
                new Beat(Voice.Narration, "脚步声还在往前走。", "FootstepsAway"),
                new Beat(Voice.XiaoMing, "向老师！"),
                new Beat(Voice.Narration, "脚步声停下。胖子鬼猛地转向门口，随即缩到最里面的隔间旁。", motion: Motion.RightRecoil)),
            new Shot("教学楼厕所 · 门边", Restroom, Ming, Teacher, Color.white,
                new Beat(Voice.XiangQing, "小明？"),
                new Beat(Voice.Narration, "我贴着门框挪了出去。走到向老师身边，我才敢回头。隔间的门半开着，旁边已经空了。", "Footsteps", Motion.Step, codex: CodexCue.RestroomHelp)),
            new Shot("厕所外走廊", Art + "SchoolCorridor", Ming, Teacher, Color.white,
                new Beat(Voice.XiangQing, "有人堵你？"),
                new Beat(Voice.Narration, "我点了点头。"),
                new Beat(Voice.XiangQing, "看清是谁了吗？"),
                new Beat(Voice.Narration, "我攥着湿袖口，没说话。"),
                new Beat(Voice.Narration, "预备铃响。走廊里有人催同伴快点，几扇教室门陆续关上。", Sfx + "SchoolBell"),
                new Beat(Voice.XiangQing, "先跟我去办公室。等你想好怎么说，再说。")),
            new Shot("教师办公室", Office, Ming, Teacher, Color.white,
                new Beat(Voice.Narration, "桌上摊着几本作业，旁边有个杯盖倒扣着。向青拉开一把椅子，抽了张纸巾递过来。", Sfx + "Paper", codex: CodexCue.Office),
                new Beat(Voice.XiangQing, "擦一下。水都顺着袖子往下滴了。"),
                new Beat(Voice.Narration, "我把湿袖口裹进纸巾里。纸很快透了一层。"),
                new Beat(Voice.XiangQing, "刚才那个人，你在班里见过吗？"),
                new Beat(Voice.XiaoMing, "上课的时候……就在周霸的座位上。"),
                new Beat(Voice.XiangQing, "周霸今天请假了。你看到的是谁？"),
                new Beat(Voice.XiaoMing, "我不知道。"),
                new Beat(Voice.Narration, "我垂下视线。纸巾在手里捏出一声轻响。", Sfx + "Paper", Motion.Look),
                new Beat(Voice.Thought, "说出来，老师也会问我是不是看错了吧。"),
                new Beat(Voice.XiangQing, "你从哪儿看见的？从那儿讲也行。"),
                new Beat(Voice.XiaoMing, "我拿作业本的时候。它就坐在那儿，看着我。"),
                new Beat(Voice.XiangQing, "刚才在厕所里的，也是它？"),
                new Beat(Voice.Narration, "我点头。向老师还在等我往下说。"),
                new Beat(Voice.XiaoMing, "老师……我好像能看见鬼。"),
                new Beat(Voice.Narration, "办公室里静了一会儿。窗外有人把窗扣扳上，轻轻一响。", "Latch"),
                new Beat(Voice.XiangQing, "这话你跟别人说过吗？"),
                new Beat(Voice.XiaoMing, "没有。"),
                new Beat(Voice.XiangQing, "那下回再碰见，先往有人的地方走。找得到我就叫我，像刚才那样。"),
                new Beat(Voice.XiaoMing, "您听见第一声了吗？"),
                new Beat(Voice.XiangQing, "第一声没听清。下次喊大点儿。"),
                new Beat(Voice.Narration, "我把纸巾翻了个面，把手心也擦了擦。", Sfx + "Paper"),
                new Beat(Voice.XiangQing, "回去上课吧。要是老师问你怎么晚了，就说我找你有事。")),
            new Shot("办公室门口", Office, Ming, Xu, Color.white,
                new Beat(Voice.Narration, "我朝门口走。另一张办公桌旁传来一声轻响，水果刀的刀尖碰到瓷盘。", Sfx + "Ceramic", Motion.Step),
                new Beat(Voice.XuLi, "小明，帮我把门带一下。留条缝就行。"),
                new Beat(Voice.Narration, "我扶住门，回头看了一眼。徐老师正低头削苹果，果皮垂在瓷盘边上，已经绕了一圈。", codex: CodexCue.XuLi)),
            new Shot("办公室 · 徐莉的桌前", Art + "ApplePeel", null, null, Color.white,
                new Beat(Voice.Narration, "刀往前推了一点，果皮断开，落在盘子里。"),
                new Beat(Voice.XuLi, "这么窄就够了。谢谢啊。")),
            new Shot("教师办公室外", Art + "SchoolCorridor", Ming, null, Color.white,
                new Beat(Voice.Narration, "我点点头，把门轻轻带上。走廊深处传来老师领读的声音。我朝教室那边走去。", "Footsteps", Motion.Step)));
    }
}
