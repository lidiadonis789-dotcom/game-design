namespace CountyMystery.UI
{
    internal enum CodexCategory { Person, Place, Event, Item }

    internal enum CodexCue
    {
        None, ParkMeeting, School, RoomDiscovered,
        Shopkeeper, DrainEarring, CatEncounter, CatAgain,
        PoliceStation, FirstReport, XiangQing, RoofRescue,
        NewsPartner, PoliceQuestioning, XuLi, XuLiAbsent,
        RoomEvidence, Father, ShopStreet, AlleyWitness,
        Home, Restroom, Office, Roof,
        TeacherHome, Popsicle, Infirmary, RestroomHelp,
        NewsReport, EvidenceSubmitted, SecondReport, CoatAtHome,
        Ring, OfficeEarring, MoneyTaken, MoneyReturned,
        LetterFound, LetterOpened
    }

    internal static class CodexCatalog
    {
        internal static readonly string[] CategoryNames = { "人物", "场所", "事件", "物品" };

        internal sealed class Revision
        {
            internal readonly CodexCue Cue;
            internal readonly string Description, Artwork;

            internal Revision(CodexCue cue, string description, string artwork = null)
            {
                Cue = cue;
                Description = description;
                Artwork = artwork;
            }
        }

        internal sealed class Entry
        {
            internal readonly string Id, Title, Artwork;
            internal readonly CodexCategory Category;
            internal readonly Revision[] Revisions;

            internal Entry(string id, CodexCategory category, string title, string artwork, params Revision[] revisions)
            {
                Id = id;
                Category = category;
                Title = title;
                Artwork = artwork;
                Revisions = revisions;
            }
        }

        internal static readonly Entry[] Entries =
        {
            new Entry("xiaoming", CodexCategory.Person, "小明", "XiaoMing",
                new Revision(CodexCue.ParkMeeting, "故事的主角。周日下午，他到公园找小刚玩跳格子。"),
                new Revision(CodexCue.School, "小明是向青班上的学生。在同学议论小巷案件时，他独自记得前一晚看见的情景。")),
            new Entry("xiaogang", CodexCategory.Person, "小刚", "XiaoGang",
                new Revision(CodexCue.ParkMeeting, "小明的朋友。在公园等小明一起跳格子，还特意把第八格画大，好让两个人坐下歇一会儿。"),
                new Revision(CodexCue.RoomDiscovered, "小明的朋友。两人在公园玩跳格子，后来一起追着黑猫来到向青家屋后，从窗户进入了那间没有门的房间。")),
            new Entry("shopkeeper", CodexCategory.Person, "店主", "Shopkeeper",
                new Revision(CodexCue.Shopkeeper, "公园附近小卖部的店主。小明傍晚回到店里时，他正在搬货，并卖了一根火腿肠给小明。"),
                new Revision(CodexCue.DrainEarring, "公园附近小卖部的店主。他提醒小明，巷口的警戒带虽已撤掉，里头的沟盖还翘着。")),
            new Entry("black-cat", CodexCategory.Person, "黑猫", "BlackCatCG",
                new Revision(CodexCue.CatEncounter, "躲在小卖部门口台阶下面。小明把半根火腿肠搁在台阶边，它等小明退开才叼走。"),
                new Revision(CodexCue.RoomDiscovered, "小明曾在小卖部门口喂过它。周六，它从向青家屋后的半开窗户钻进去，小明和小刚跟过去发现了房间。", "ChapterFour/BackWindowCat"),
                new Revision(CodexCue.CatAgain, "小明再次在小卖部门口遇见它。这次它就在离小明一步远的地方吃火腿肠。", "ChapterFour/CatFinal")),
            new Entry("officer", CodexCategory.Person, "值班民警", "Officer",
                new Revision(CodexCue.PoliceStation, "周日夜里在派出所值班。小明跑进值班室时，他抬头询问发生了什么。"),
                new Revision(CodexCue.FirstReport, "听完小明对巷内情况的描述后，他通知同事到场查看，也让小明有新发现就回来告诉他。")),
            new Entry("xiangqing", CodexCategory.Person, "向青", "ChapterTwo/XiangQing",
                new Revision(CodexCue.XiangQing, "小明的班主任。周一上课前，他提醒同学放学走大路，别钻进围起来的地方。"),
                new Revision(CodexCue.RoofRescue, "小明的班主任。小明在天台矮墙边遇险时，他抓住小明，把他拉回安全处。"),
                new Revision(CodexCue.NewsPartner, "小明的班主任。看见校医室电视上的照片后，他告诉小明，照片上的遇害者是他的女朋友。"),
                new Revision(CodexCue.PoliceQuestioning, "小明的班主任。校医室的新闻上出现过他女朋友的照片。小明向民警报告无门房间后，看到向青在两名民警陪同下走进派出所。")),
            new Entry("xuli", CodexCategory.Person, "徐莉", "ChapterTwo/XuLi",
                new Revision(CodexCue.XuLi, "学校的英语老师。小明在办公室碰见她时，她正在削苹果，请小明带门时留一条缝。"),
                new Revision(CodexCue.XuLiAbsent, "学校的英语老师。周四她没有来上英语课，课代表去办公室也没看见她的包。"),
                new Revision(CodexCue.RoomEvidence, "学校的英语老师。周四缺席后，小明和小刚在向青家屋后那间无门的房间里认出了她。")),
            new Entry("father", CodexCategory.Person, "小明的父亲", "ChapterFour/Father",
                new Revision(CodexCue.Father, "小明的父亲。周六早上，他带着包子回家，问起小明腿上的伤，也告诉小明鞋柜上放了钱。")),
            new Entry("shop", CodexCategory.Place, "小卖部", "ShopStreet",
                new Revision(CodexCue.ShopStreet, "公园附近的小店，也被称作杂货店。午后店里有孩子说话，柜台上卖零食。")),
            new Entry("park", CodexCategory.Place, "公园", "Park",
                new Revision(CodexCue.ParkMeeting, "小明和小刚周日下午会面的地方。地上用白线画了跳格子，最末一格画得格外宽。")),
            new Entry("alley", CodexCategory.Place, "公园旁的小巷", "AlleyMouth",
                new Revision(CodexCue.AlleyWitness, "靠近公园和小卖部。夜里路灯照不到巷子深处，小明从巷口看见墙边有人，地上还躺着一个女人。"),
                new Revision(CodexCue.DrainEarring, "周日夜里的目击地点。周三警戒带已经撤掉，小明在墙根排水沟边发现了一只耳环。", "ChapterThree/AlleyDayDrain")),
            new Entry("station", CodexCategory.Place, "派出所", "PoliceOffice",
                new Revision(CodexCue.PoliceStation, "离小卖部不远。周日夜里值班室还亮着灯，小明跑来向民警求助。")),
            new Entry("home", CodexCategory.Place, "小明家", "HomeFoyer",
                new Revision(CodexCue.Home, "小明住在派出所附近的一栋居民楼里。进门是玄关，往里是客厅，他的房间门内装着插销。")),
            new Entry("school", CodexCategory.Place, "学校与教室", "ChapterTwo/Classroom",
                new Revision(CodexCue.School, "小明上课的学校。周一早晨同学们在教室里议论公园旁的小巷，向青走到讲台前开始上课。")),
            new Entry("restroom", CodexCategory.Place, "教学楼厕所", "ChapterTwo/RestroomSink",
                new Revision(CodexCue.Restroom, "教学楼里的厕所。小明到水池边清洗耳朵后面，水龙头上方的镜子可以照见门边。")),
            new Entry("office", CodexCategory.Place, "教师办公室", "ChapterTwo/FacultyOffice",
                new Revision(CodexCue.Office, "向青和徐莉工作的地方。小明在厕所求救后，向青把他带到这里坐下，并递给他纸巾。")),
            new Entry("roof", CodexCategory.Place, "教学楼天台", "ChapterTwo/SchoolRoof",
                new Revision(CodexCue.Roof, "从教学楼楼梯能上到天台，边缘围着矮墙。周二中午，小明带着饭盒上来。")),
            new Entry("xiangqing-home", CodexCategory.Place, "向青家", "ChapterThree/TeacherHome",
                new Revision(CodexCue.TeacherHome, "小明周三中午第一次来这里吃饭。玄关有两双拖鞋，饭桌不远处摆着一个盖着厚毯子的矮柜。"),
                new Revision(CodexCue.Popsicle, "向青家饭桌旁的矮柜是冰柜。周五中午，向青打开柜盖，从里面给小明拿了一根冰棍。"),
                new Revision(CodexCue.RoomDiscovered, "向青家屋后有一扇从正门看不到的低窗。小明和小刚跟着黑猫到窗边，发现它通向一个没有门的房间。", "ChapterFour/BackWindowCat")),
            new Entry("infirmary", CodexCategory.Place, "校医室", "ChapterThree/Infirmary",
                new Revision(CodexCue.Infirmary, "小明在操场上膝盖疼起来，被带到这里处理伤口。床边有布帘，屋里的电视正在播新闻。")),
            new Entry("hidden-room", CodexCategory.Place, "没有门的房间", "ChapterFour/HiddenRoom",
                new Revision(CodexCue.RoomDiscovered, "藏在向青家屋后那扇低窗的另一边。小明绕着墙摸了一圈，没找到门。窗户是房间里唯一的光源。")),
            new Entry("alley-witness", CodexCategory.Event, "小巷目击", "AlleyCG",
                new Revision(CodexCue.AlleyWitness, "周日夜里，小明听见巷内一声闷响，探头看见穿棕色皮衣的人蹲在墙边，旁边躺着一个女人。")),
            new Entry("first-report", CodexCategory.Event, "第一次报案", "PoliceOffice",
                new Revision(CodexCue.FirstReport, "小明把自己在小巷看见的情况告诉值班民警。民警用对讲机通知附近的同事先去查看。")),
            new Entry("restroom-help", CodexCategory.Event, "厕所里的求救", "ChapterTwo/RestroomDoor",
                new Revision(CodexCue.RestroomHelp, "小明在厕所里被胖子鬼堵在门边。他听到向青经过，开口喊住老师，随后走出了厕所。")),
            new Entry("roof-rescue", CodexCategory.Event, "天台获救", "ChapterTwo/RooftopGrip",
                new Revision(CodexCue.RoofRescue, "周二中午，小明在天台矮墙边失去平衡。向青抓住他的手，把他拉了回来。")),
            new Entry("first-visit", CodexCategory.Event, "第一次做客", "ChapterThree/TeacherDining",
                new Revision(CodexCue.TeacherHome, "周三中午，小明到向青家吃饭。向青把番茄炒蛋和青菜推给他。小明后来留意到墙边盖着厚毯子的矮柜。")),
            new Entry("xuli-absent", CodexCategory.Event, "徐莉缺席", "ChapterTwo/FacultyOffice",
                new Revision(CodexCue.XuLiAbsent, "周四英语课前，课代表去过办公室，发现徐莉的包不在。同学们猜今天会有人代课。")),
            new Entry("infirmary-news", CodexCategory.Event, "校医室的新闻", "ChapterThree/Infirmary",
                new Revision(CodexCue.NewsReport, "校医室的电视播出公园附近小巷案件的进展，警方已确认死者身份。"),
                new Revision(CodexCue.NewsPartner, "小明在校医室看到遇害者的照片。向青说照片是他拍的，照片上的人是他的女朋友。", "ChapterThree/NewsPortrait")),
            new Entry("evidence", CodexCategory.Event, "交出证物", "ChapterFour/EvidenceDesk",
                new Revision(CodexCue.EvidenceSubmitted, "周六上午，小明把排水沟边捡到的耳环和徐莉桌上的信一起交给民警，也说明了它们各自的来处。")),
            new Entry("room-discovery", CodexCategory.Event, "屋后的窗", "ChapterFour/BackWindowCat",
                new Revision(CodexCue.RoomEvidence, "黑猫从向青家屋后的窗户钻进去。小明和小刚从窗户进入一间没有门的房间，在那里认出了徐莉和新闻照片上的女人。")),
            new Entry("second-report", CodexCategory.Event, "再去派出所", "ChapterFour/WindowSketch",
                new Revision(CodexCue.SecondReport, "小明向民警讲述在向青家屋后的发现，指明了窗户的位置。"),
                new Revision(CodexCue.PoliceQuestioning, "小明画下通往屋后窗户的路线。民警请同事去查看，稍后小明看见向青在两名民警陪同下走进派出所。")),
            new Entry("cat-again", CodexCategory.Event, "又见黑猫", "ChapterFour/CatFinal",
                new Revision(CodexCue.CatAgain, "周日下午，小明回到小卖部外，黑猫又从台阶底下探出头来。这次它在离小明一步远的地方吃完了火腿肠。")),
            new Entry("ham", CodexCategory.Item, "火腿肠", "BlackCatCG",
                new Revision(CodexCue.CatEncounter, "小明在小卖部买的零食。他掰下一半放在台阶边，等黑猫自己过来叼走。")),
            new Entry("brown-jacket", CodexCategory.Item, "棕色皮衣", "AlleyCG",
                new Revision(CodexCue.AlleyWitness, "小明在巷内看见那人穿着棕色皮衣。在暗处能辨出衣服的颜色，脸看不清。"),
                new Revision(CodexCue.CoatAtHome, "小明在父亲衣柜里看见相近颜色的袖子。他记得巷里那人穿着棕皮衣，但想不起袖口是不是有同样的缝线。", "ChapterTwo/WardrobeEvidence")),
            new Entry("ring", CodexCategory.Item, "订婚戒指", "ChapterTwo/EngagementRing",
                new Revision(CodexCue.Ring, "向青在办公室拿出一只戒指，告诉小明这是准备和女朋友订婚用的。")),
            new Entry("office-earring", CodexCategory.Item, "办公室里的耳环", "ChapterTwo/StainedEarringCloseUp",
                new Revision(CodexCue.OfficeEarring, "小明从办公室桌缝找出来的耳环，一侧有一点暗红。徐莉认领后把它包起来放进抽屉。")),
            new Entry("drain-earring", CodexCategory.Item, "排水沟的耳环", "ChapterThree/DrainEarring",
                new Revision(CodexCue.DrainEarring, "小明在小巷排水沟边捡到的耳环，下面坠着小珠子。它很像徐莉的那只，小明还不能肯定它们是一对。"),
                new Revision(CodexCue.EvidenceSubmitted, "状态 · 已交给警方。小明说明它是在周三从小巷排水沟边捡到的，也提到了在办公室见过的另一只耳环。", "ChapterFour/EvidenceDesk")),
            new Entry("money", CodexCategory.Item, "折过的纸币", "ChapterTwo/WardrobeEvidence",
                new Revision(CodexCue.MoneyTaken, "小明从父亲衣柜里抽出一张纸币，把它折好塞进书包内兜。"),
                new Revision(CodexCue.MoneyReturned, "一张带着相同歪折痕的纸币出现在小明课桌上。他认出了自己的折痕，还不知道是谁把它放回来的。", "ChapterThree/ReturnedMoney")),
            new Entry("letter", CodexCategory.Item, "写给向青的信", "ChapterThree/LetterEnvelope",
                new Revision(CodexCue.LetterFound, "小明在徐莉桌上发现一个没封口的信封，上面写着向青的名字。"),
                new Revision(CodexCue.LetterOpened, "信写给向青，落款空着。写信的人说还会去找「她」，纸角的英文把 together 写成了 togehter。", "ChapterThree/LetterOpen"),
                new Revision(CodexCue.EvidenceSubmitted, "状态 · 已交给警方。小明告诉民警信来自徐莉桌上，并说清了自己看见的内容，以及仍然不知道的事。", "ChapterFour/EvidenceDesk")),
            new Entry("popsicle", CodexCategory.Item, "冰棍", "ChapterThree/FreezerPopsicles",
                new Revision(CodexCue.Popsicle, "向青周五中午从盖着厚毯子的冰柜里拿出一根冰棍给小明，包装上还裹着一层霜。")),
        };
    }
}
