using static CountyMystery.UI.ChapterOne;
using Color = UnityEngine.Color;

namespace CountyMystery.UI
{
    internal static partial class ChapterTwo
    {
        internal const string Art = "ChapterTwo/";
        private const string Sfx = Art + "Sfx/";
        private const string Ming = "XiaoMing";
        private const string Classroom = Art + "Classroom";
        private const string Teacher = Art + "XiangQing";

        internal static readonly Node ClassroomMorning = new Node("2-1", "周一的教室", "周一上午",
            "同学们在议论昨晚的小巷。周霸的座位上，坐着一个只有我看得见的东西。", Classroom,
            new Shot("教室 · 周一上午", Classroom, Ming, null, Color.white,
                new Beat(Voice.Narration, "几个人围在窗边说话。有人拉开椅子，有人在桌上拍平卷起来的作业本。", Sfx + "Desks"),
                new Beat(Voice.ClassmateA, "我妈今天非要送我到校门口。她说那条小巷昨晚死人了。"),
                new Beat(Voice.ClassmateB, "就小卖部旁边那条？"),
                new Beat(Voice.ClassmateA, "对，我早上还想从那儿抄近路呢。两头都拉上带子了，过不去。"),
                new Beat(Voice.Narration, "我走到桌旁。拉链拉开一半，停住了。", motion: Motion.Step),
                new Beat(Voice.Thought, "昨天那个阿姨……死了？"),
                new Beat(Voice.Narration, "我把作业本拿出来。拿错了，又塞回去换了一本。", Sfx + "Paper"),
                new Beat(Voice.ClassmateB, "小明，你回家也走那边吧？"),
                new Beat(Voice.XiaoMing, "……嗯。"),
                new Beat(Voice.ClassmateB, "那你昨天——"),
                new Beat(Voice.ClassMonitor, "数学作业往前传！没写名字的自己补上，我交过去可不帮你们认。"),
                new Beat(Voice.Narration, "桌面接连响起作业本落下的声音。我把作业往前递。前桌伸手接过去，顺势朝后排看了一眼。", Sfx + "Desks"),
                new Beat(Voice.FrontDesk, "周霸还没来？那我把本子放桌上了啊。")),
            new Shot("教室后排 · 上课前", Art + "ClassroomRear", null, Art + "PudgyGhost", Color.white,
                new Beat(Voice.Narration, "一本作业落在周霸桌上。胖子鬼坐在周霸的椅子上，脸朝着我。", Sfx + "Desks"),
                new Beat(Voice.Narration, "我赶紧低下头。"),
                new Beat(Voice.Thought, "那是周霸的位置。"),
                new Beat(Voice.Thought, "……别再看了。")),
            new Shot("教室 · 上课", Classroom, Ming, Teacher, Color.white,
                new Beat(Voice.Narration, "上课铃响。门口的说话声停了，几把椅子接连往里收。向青走到讲台旁。", Sfx + "SchoolBell", codex: CodexCue.School),
                new Beat(Voice.XiangQing, "刚才在门外就听见你们说巷子的事了。放学走大路，围起来的地方别钻进去看。", codex: CodexCue.XiangQing),
                new Beat(Voice.ClassmateA, "老师，那到底是不是杀人啊？"),
                new Beat(Voice.XiangQing, "等警察查清楚。现在把书翻到二十八页。昨天那道题，谁愿意上来写一下？"),
                new Beat(Voice.Narration, "响起一阵翻书声。粉笔碰上黑板，写了几下。", Sfx + "Chalk"),
                new Beat(Voice.Narration, "我刚把书翻开，后领就凉了一下。接着，又有一小团湿乎乎的东西打在我耳朵后面。")),
            new Shot("教室 · 桌角", Art + "DeskCorner", null, null, Color.white,
                new Beat(Voice.Narration, "身后响起一声很轻的“噗”。一小团透明的黏液落在桌角，慢慢往下淌。", Sfx + "SoftPop"),
                new Beat(Voice.Thought, "要回头吗？", decision: new Decision("回头", "不回头", continueWithSecond: true))),
            new Shot("教室 · 上课", Classroom, Ming, Teacher, Color.white,
                new Beat(Voice.Thought, "眼睛看书。"),
                new Beat(Voice.Thought, "就看这一行。"),
                new Beat(Voice.XiangQing, "小明，你来念一下题目。就黑板上那道。"),
                new Beat(Voice.Narration, "粉笔声停下。我抬起视线。", motion: Motion.Look),
                new Beat(Voice.XiaoMing, "……一辆车从学校出发，每小时走四十千米。"),
                new Beat(Voice.XiangQing, "好。还差一个条件，下一句呢？"),
                new Beat(Voice.Narration, "背后又响了一声。我轻轻一颤。", Sfx + "SoftPop", Motion.Stumble),
                new Beat(Voice.Narration, "我用手指按住书页。刚才念到哪儿，我已经找不着了。"),
                new Beat(Voice.XiangQing, "第二行，从‘两小时后’开始。"),
                new Beat(Voice.XiaoMing, "两小时后……这辆车离学校有多远？"),
                new Beat(Voice.XiangQing, "好，坐下吧。谁来说说怎么算？"),
                new Beat(Voice.Narration, "教室另一边有人举手，椅子轻轻一响。向青走向黑板，粉笔声重新响起。", Sfx + "Chalk"),
                new Beat(Voice.Narration, "我趁大家都在看黑板，用袖口蹭了蹭耳朵后面。袖子上多了一小块湿印。"),
                new Beat(Voice.Narration, "下课铃响。椅脚拖动，走廊里一下子吵了起来。", Sfx + "SchoolBell"),
                new Beat(Voice.FrontDesk, "小明，借过一下，我去交本子。"),
                new Beat(Voice.Narration, "我侧身让开，等前桌抱着作业走出去，才跟着站起来。", motion: Motion.Step),
                new Beat(Voice.Thought, "去厕所洗一下吧。")),
            new Shot("教室外走廊 · 下课后", Art + "SchoolCorridor", null, null, Color.white,
                new Beat(Voice.Narration, "我走出教室。身后的说话声渐渐远了。", "Footsteps")));
    }
}
