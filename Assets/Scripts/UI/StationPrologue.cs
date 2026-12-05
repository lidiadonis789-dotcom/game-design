using System;
using UnityEngine;
using UnityEngine.UI;

namespace CountyMystery.UI
{
    internal sealed class StationPrologue
    {
        private readonly struct Line
        {
            public readonly string Speaker;
            public readonly string Text;

            public Line(string speaker, string text)
            {
                Speaker = speaker;
                Text = text;
            }
        }

        private static readonly Line[] Script =
        {
            new Line("管理员", "孩子，醒醒。听得见我说话吗？"),
            new Line("", "你睁开眼，脸颊贴着一层凉水。有人弯下腰，挡住了照在你眼睛上的光。"),
            new Line("管理员", "先用手撑一下。水很浅，底下是实地。"),
            new Line("", "你把手按下去，掌心碰到了地面。水连指节都没盖住。你撑着坐起来，抹了一把脸，才看清面前的人。"),
            new Line("", "那是个戴着兜帽的老人，白胡子一直垂到胸口。帽顶上方悬着一圈细细的金光。你仰头看了好一会儿，连他什么时候直起身都没留意。"),
            new Line("管理员", "能站起来吗？"),
            new Line("", "你点点头，试着站稳。脚边的水晃了两下，刚好漫过鞋底。四周都是这样的蓝水，不远处有一座白色车站。站台上空荡荡的，玻璃门上映着几朵云。"),
            new Line("主角", "这里是哪儿？你是谁？"),
            new Line("管理员", "这里是列车站。我是这儿的管理员。刚才我出来开门，看见你躺在水里，就过来叫你了。"),
            new Line("主角", "管理员，你能送我回去吗？"),
            new Line("管理员", "你要去哪儿？"),
            new Line("主角", "回家。"),
            new Line("管理员", "那你家在哪儿？"),
            new Line("", "你张开嘴，本以为马上就能答出来。管理员站在原地等着。过了一会儿，你还是没出声。"),
            new Line("主角", "……我想不起来了。"),
            new Line("", "管理员点点头，转身朝那座白色车站走去。走了两步，他发现你还站在原地，便停下来回头看你。"),
            new Line("管理员", "跟我来吧。我有办法让你回去。"),
            new Line("", "你跟了上去。水底很平，每走一步，脚边就散开一圈浅浅的波纹。到了站台边，管理员先迈上一级白色台阶，伸手扶住玻璃门。你踩上去的时候，鞋底带起的水在台阶上留下两个深色的印子。"),
            new Line("管理员", "进来吧。湿了也没关系，等会儿就干了。"),
            new Line("", "候车室里摆着几排空椅子。窗边有一张木桌，桌上放着几支削好的铅笔。你以为他会从抽屉里拿张地图出来，他却走到屋子另一头，在一面白墙前停了下来。"),
            new Line("", "墙上钉着许多张纸。有几张被红绳连在一起，还有几张单独挂着。你凑近去看，才发觉每张纸的右上角都印着一个日期和钟点。除此之外，整张纸都是空白的。"),
            new Line("主角", "这些纸是做什么的？"),
            new Line("管理员", "上头是些你需要想起来的时间。那时候你在哪儿，在做什么，身边有谁，我都得问你。"),
            new Line("主角", "你知道是什么时候，怎么会不知道发生了什么？"),
            new Line("管理员", "我能查到的就这些。剩下的，要靠你自己慢慢想。想起来了，就写在那张纸上。"),
            new Line("", "你看了看离自己最近的一张。那个钟点读起来很普通，你念了一遍，什么也没想起来。"),
            new Line("主角", "一定要记得那么准吗？我平时都不看表。"),
            new Line("管理员", "不用。你先想想那时候听见过什么，有没有谁跟你说过一句话。哪怕只想起来一句，也可以先写一句。写着写着，说不定就想起来，那句话是谁说的了。"),
            new Line("主角", "那要是我想起的是更早的事呢？"),
            new Line("管理员", "要是跟它有关，就一道写上。你可以写那件事是怎么开始的，也可以写后来发生了什么。记不清的地方先空着，等想起来再补。"),
            new Line("", "管理员回到窗边，挑了一支铅笔，在废纸上划了两下。他把笔递给你，又搬来一把椅子。椅子有条腿不太稳，他蹲下去，拿叠过的纸片垫了垫。"),
            new Line("主角", "我把这些都写完，就能想起家在哪儿了吗？"),
            new Line("管理员", "等你把前后的事都理清楚，我就知道该送你去哪儿了。到时候我带你去站台，坐电车回家。"),
            new Line("主角", "要是我写得很慢，车先开走了呢？"),
            new Line("管理员", "你写完了，车才会来。坐吧，慢慢想。"),
            new Line("", "你坐到那张椅子上，把铅笔横放在膝盖上。窗外传来水拍着台阶的声音。你又看了一眼纸上的钟点。这一次，你忽然记起有人从身后喊了你一声。那声音很近，你当时却没有马上回头。"),
            new Line("管理员", "想起什么了？"),
            new Line("", "你握紧铅笔，抬头看向那张纸。")
        };

        private const int TwoShotStarts = 7;
        private const int WaitingRoomStarts = 19;
        private const int FirstMemoryStarts = 35;
        private static readonly Color Ink = new Color32(20, 51, 74, 255);
        public GameObject Page { get; }
        private readonly Action finish;
        private readonly Image narratorPortrait;
        private readonly Image playerPortrait;
        private readonly Image wall;
        private readonly Text name;
        private readonly Text body;
        private readonly Text next;
        private int position;

        public StationPrologue(Transform parent, Font font, Sprite station, Sprite waitingRoom, Action onFinish)
        {
            finish = onFinish;
            var page = CreateRect(parent, "Station Prologue", Vector2.zero, Vector2.zero);
            Stretch(page);
            Page = page.gameObject;
            Page.SetActive(false);

            var background = AddImage(page, "Station", station, Vector2.zero, Vector2.zero);
            Stretch(background.rectTransform);
            MenuAtmosphere.Attach(background.rectTransform);
            wall = AddImage(page, "Waiting Room", waitingRoom, Vector2.zero, Vector2.zero);
            Stretch(wall.rectTransform);
            if (waitingRoom == null) wall.color = new Color32(242, 239, 231, 255);
            playerPortrait = AddPortrait(page, "Protagonist", new Vector2(-290, -28), new Vector2(420, 500));
            narratorPortrait = AddPortrait(page, "Guide", new Vector2(288, -6), new Vector2(425, 600));

            var panel = AddImage(page, "Dialogue Paper", null, new Vector2(0, -253), new Vector2(1100, 178));
            panel.color = new Color32(250, 253, 255, 244);
            var edge = panel.gameObject.AddComponent<Shadow>();
            edge.effectColor = new Color32(21, 62, 85, 75);
            edge.effectDistance = new Vector2(0, -3);
            name = AddText(panel.transform, font, "Speaker", new Vector2(-264, 57), new Vector2(492, 32), 24);
            name.fontStyle = FontStyle.Bold;
            body = AddText(panel.transform, font, "Dialogue", new Vector2(0, -3), new Vector2(1020, 90), 24);

            var hit = AddImage(panel.transform, "Continue", null, new Vector2(415, -64), new Vector2(220, 42));
            hit.color = new Color32(228, 243, 250, 255);
            hit.raycastTarget = true;
            var button = hit.gameObject.AddComponent<Button>();
            button.targetGraphic = hit;
            button.onClick.AddListener(Advance);
            next = AddText(hit.transform, font, "Label", Vector2.zero, new Vector2(210, 36), 20);
            next.alignment = TextAnchor.MiddleCenter;
        }

        public void Reset()
        {
            position = 0;
            Render();
        }

        private void Advance()
        {
            if (++position == Script.Length)
            {
                finish();
                return;
            }
            Render();
        }

        private void Render()
        {
            Line line = Script[position];
            name.text = line.Speaker;
            body.text = line.Text;
            playerPortrait.color = line.Speaker == "主角" || line.Speaker.Length == 0 ? Color.white : new Color32(205, 216, 225, 255);
            narratorPortrait.color = line.Speaker == "主角" ? new Color32(205, 216, 225, 255) : Color.white;
            bool inside = position >= WaitingRoomStarts;
            bool guideSolo = position < TwoShotStarts || position == 22 || position == 24;
            bool playerSolo = position >= FirstMemoryStarts && line.Speaker.Length == 0;
            wall.gameObject.SetActive(inside);
            playerPortrait.gameObject.SetActive(!guideSolo);
            narratorPortrait.gameObject.SetActive(!playerSolo);
            playerPortrait.rectTransform.anchoredPosition = new Vector2(playerSolo ? 0 : inside ? -438 : -290, -28);
            narratorPortrait.rectTransform.anchoredPosition = new Vector2(guideSolo ? 0 : inside ? 38 : 288, -6);
            next.text = position == Script.Length - 1 ? "查看线索墙" : "继续  ›";
        }

        private static Image AddPortrait(Transform parent, string label, Vector2 position, Vector2 size)
        {
            var sprite = Resources.Load<Sprite>("Prologue/" + label);
            var portrait = AddImage(parent, label, sprite, position, size);
            portrait.preserveAspect = true;
            portrait.enabled = sprite != null;
            return portrait;
        }

        private static RectTransform CreateRect(Transform parent, string label, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(label, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static Image AddImage(Transform parent, string label, Sprite sprite, Vector2 position, Vector2 size)
        {
            var image = CreateRect(parent, label, position, size).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        private static Text AddText(Transform parent, Font font, string label, Vector2 position, Vector2 size, int fontSize)
        {
            var text = CreateRect(parent, label, position, size).gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = fontSize;
            text.color = Ink;
            text.alignment = TextAnchor.MiddleLeft;
            text.raycastTarget = false;
            return text;
        }
    }
}

