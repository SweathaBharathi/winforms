// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms.DataBinding.TestUtilities;

namespace System.Windows.Forms.Tests;

public class ToolStripMenuItemTests
{
    [WinFormsFact]
    public void ToolStripMenuItem_Ctor_Default()
    {
        using SubToolStripMenuItem item = new();
        Assert.NotNull(item.AccessibilityObject);
        Assert.Same(item.AccessibilityObject, item.AccessibilityObject);
        Assert.Null(item.AccessibleDefaultActionDescription);
        Assert.Null(item.AccessibleDescription);
        Assert.Null(item.AccessibleName);
        Assert.Equal(AccessibleRole.Default, item.AccessibleRole);
        Assert.Equal(ToolStripItemAlignment.Left, item.Alignment);
        Assert.False(item.AllowDrop);
        Assert.Equal(AnchorStyles.Top | AnchorStyles.Left, item.Anchor);
        Assert.True(item.AutoSize);
        Assert.False(item.AutoToolTip);
        Assert.True(item.Available);
        Assert.Equal(Control.DefaultBackColor, item.BackColor);
        Assert.Null(item.BackgroundImage);
        Assert.Equal(ImageLayout.Tile, item.BackgroundImageLayout);
        Assert.Equal(new Rectangle(0, 0, 32, 19), item.Bounds);
        Assert.True(item.CanSelect);
        Assert.True(item.CanRaiseEvents);
        Assert.Null(item.Container);
        Assert.Equal(new Rectangle(-2, 2, 36, 15), item.ContentRectangle);
        Assert.False(item.DefaultAutoToolTip);
        Assert.Equal(ToolStripItemDisplayStyle.ImageAndText, item.DefaultDisplayStyle);
        Assert.Equal(new Padding(0, 0, 0, 0), item.DefaultMargin);
        Assert.Equal(new Padding(4, 0, 4, 0), item.DefaultPadding);
        Assert.Equal(new Size(32, 19), item.DefaultSize);
        Assert.False(item.DesignMode);
        Assert.True(item.DismissWhenClicked);
        Assert.Equal(ToolStripItemDisplayStyle.ImageAndText, item.DisplayStyle);
        Assert.Equal(DockStyle.None, item.Dock);
        Assert.False(item.DoubleClickEnabled);
        Assert.Equal(ToolStripDropDownDirection.Default, item.DropDownDirection);
        Assert.Equal(Point.Empty, item.DropDownLocation);
        Assert.False(item.Checked);
        Assert.False(item.CheckOnClick);
        Assert.Equal(CheckState.Unchecked, item.CheckState);
        Assert.True(item.Enabled);
        Assert.NotNull(item.Events);
        Assert.Same(item.Events, item.Events);
        Assert.NotNull(item.Font);
        Assert.NotSame(Control.DefaultFont, item.Font);
        Assert.Same(item.Font, item.Font);
        Assert.Equal(Control.DefaultForeColor, item.ForeColor);
        Assert.False(item.HasDropDownItems);
        Assert.False(item.HasDropDown);
        Assert.Equal(19, item.Height);
        Assert.Null(item.Image);
        Assert.Equal(ContentAlignment.MiddleCenter, item.ImageAlign);
        Assert.Equal(-1, item.ImageIndex);
        Assert.Empty(item.ImageKey);
        Assert.Equal(ToolStripItemImageScaling.SizeToFit, item.ImageScaling);
        Assert.Equal(Color.Empty, item.ImageTransparentColor);
        Assert.False(item.IsDisposed);
        Assert.False(item.IsMdiWindowListEntry);
        Assert.False(item.IsOnDropDown);
        Assert.False(item.IsOnOverflow);
        Assert.True(item.IsTopLevel);
        Assert.Equal(Padding.Empty, item.Margin);
        Assert.Null(item.MdiForm);
        Assert.Equal(MergeAction.Append, item.MergeAction);
        Assert.Equal(-1, item.MergeIndex);
        Assert.Empty(item.Name ?? string.Empty);
        Assert.Equal(ToolStripItemOverflow.Never, item.Overflow);
        Assert.Null(item.OwnerItem);
        Assert.Equal(new Padding(4, 0, 4, 0), item.Padding);
        Assert.Null(item.Parent);
        Assert.Equal(ToolStripItemPlacement.None, item.Placement);
        Assert.False(item.Pressed);
        Assert.Equal(RightToLeft.Inherit, item.RightToLeft);
        Assert.False(item.RightToLeftAutoMirrorImage);
        Assert.False(item.Selected);
        Assert.Equal(SystemInformation.MenuAccessKeysUnderlined, item.ShowKeyboardCues);
        Assert.Equal(Keys.None, item.ShortcutKeys);
        Assert.True(item.ShowShortcutKeys);
        Assert.Null(item.Site);
        Assert.Equal(new Size(32, 19), item.Size);
        Assert.Null(item.Tag);
        Assert.Empty(item.Text ?? string.Empty);
        Assert.Equal(ContentAlignment.MiddleCenter, item.TextAlign);
        Assert.Equal(ToolStripTextDirection.Horizontal, item.TextDirection);
        Assert.Equal(TextImageRelation.ImageBeforeText, item.TextImageRelation);
        Assert.Null(item.ToolTipText);
        Assert.False(item.Visible);
        Assert.Equal(32, item.Width);
    }

    public static IEnumerable<TheoryDataRow<uint>> GetNativeMenuItemImage_TestData()
    {
        yield return new(PInvoke.SC_MINIMIZE);
        yield return new(PInvoke.SC_CLOSE);
        yield return new(PInvoke.SC_RESTORE);
    }

    [WinFormsTheory]
    [MemberData(nameof(GetNativeMenuItemImage_TestData))]
#pragma warning disable xUnit1039 // Preserve the original boxed uint values for xUnit's conversion to int.
    public void ToolStripMenuItem_GetNativeMenuItemImage_ReturnsExpected(int nativeMenuCommandID)
#pragma warning restore xUnit1039
    {
        using Form form = new();
        form.CreateControl();
        HMENU hmenu = PInvoke.GetSystemMenu(form, bRevert: false);
        using SubToolStripMenuItem menuItem = new(hmenu, nativeMenuCommandID, form);

        using Bitmap bitmap = menuItem.TestAccessor.Dynamic.GetNativeMenuItemImage();
        Assert.NotNull(bitmap);
    }

    [WinFormsTheory]
    [InlineData(Keys.F1)]
    [InlineData(Keys.None)]
    [InlineData(Keys.Control | Keys.Add)]
    [InlineData(Keys.Control | Keys.Alt | Keys.D)]
    [InlineData(Keys.Control | Keys.Alt | Keys.Shift | Keys.A)]
    [InlineData(Keys.Control | Keys.Alt | Keys.Shift | Keys.F1)]
    public void ToolStripMenuItem_SetShortcutKeys(Keys keys)
    {
        using SubToolStripMenuItem item = new();
        item.ShortcutKeys = keys;
        Assert.Equal(keys, item.ShortcutKeys);
    }

    [WinFormsTheory]
    [InlineData(Keys.A)]
    [InlineData(Keys.Control)]
    [InlineData(Keys.Control | Keys.Alt)]
    [InlineData(Keys.Control | Keys.Alt | Keys.Shift)]
    public void ToolStripMenuItem_SetShortcutKeys_ThrowsInvalidEnumArgumentException(Keys keys)
    {
        using SubToolStripMenuItem item = new();
        Assert.Throws<InvalidEnumArgumentException>(() => item.ShortcutKeys = keys);
    }

    [WinFormsTheory]
    [MemberData(nameof(CultureInfo_Shortcut_TestData))]
    public void ToolStripMenuItem_SetShortcutKeys_ReturnExpectedShortcutText(CultureInfo threadCulture, CultureInfo threadUICulture, string expectedShortcutText)
    {
        CultureInfo uiCulture = Thread.CurrentThread.CurrentUICulture;
        CultureInfo curCulture = Thread.CurrentThread.CurrentCulture;

        Thread.CurrentThread.CurrentUICulture = threadUICulture;
        Thread.CurrentThread.CurrentCulture = threadCulture;
        using SubToolStripMenuItem item = new();
        item.ShortcutKeys = Keys.Control | Keys.Shift | Keys.K;
        Assert.Equal(expectedShortcutText, item.GetShortcutText());

        Thread.CurrentThread.CurrentUICulture = uiCulture;
        Thread.CurrentThread.CurrentCulture = curCulture;
    }

    public static IEnumerable<TheoryDataRow<CultureInfo, CultureInfo, string>> CultureInfo_Shortcut_TestData()
    {
        yield return new(new CultureInfo("en-US"), new CultureInfo("en-US"), "Ctrl+Shift+K");
        yield return new(new CultureInfo("fr-FR"), new CultureInfo("en-US"), "Ctrl+Shift+K");
        yield return new(new CultureInfo("zh-CN"), new CultureInfo("en-US"), "Ctrl+Shift+K");
        yield return new(new CultureInfo("de-DE"), new CultureInfo("en-US"), "Ctrl+Shift+K");

        yield return new(new CultureInfo("en-US"), new CultureInfo("zh-CN"), "Ctrl+Shift+K");
        yield return new(new CultureInfo("fr-FR"), new CultureInfo("zh-CN"), "Ctrl+Shift+K");
        yield return new(new CultureInfo("zh-CN"), new CultureInfo("zh-CN"), "Ctrl+Shift+K");
        yield return new(new CultureInfo("de-DE"), new CultureInfo("zh-CN"), "Ctrl+Shift+K");

        yield return new(new CultureInfo("en-US"), new CultureInfo("fr-FR"), "Ctrl+Majuscule+K");
        yield return new(new CultureInfo("fr-FR"), new CultureInfo("fr-FR"), "Ctrl+Majuscule+K");
        yield return new(new CultureInfo("zh-CN"), new CultureInfo("fr-FR"), "Ctrl+Majuscule+K");
        yield return new(new CultureInfo("de-DE"), new CultureInfo("fr-FR"), "Ctrl+Majuscule+K");

        yield return new(new CultureInfo("en-US"), new CultureInfo("de-DE"), "Strg+Umschalttaste+K");
        yield return new(new CultureInfo("fr-FR"), new CultureInfo("de-DE"), "Strg+Umschalttaste+K");
        yield return new(new CultureInfo("zh-CN"), new CultureInfo("de-DE"), "Strg+Umschalttaste+K");
        yield return new(new CultureInfo("de-DE"), new CultureInfo("de-DE"), "Strg+Umschalttaste+K");
    }

    [WinFormsFact]
    public void ToolStripMenuItem_Ctor_ShouldInitializeCorrectly()
    {
        using Bitmap image = new(10, 10);
        string text = "Test Item";

        using ToolStripMenuItem itemWithImage = new(image);
        itemWithImage.Image.Should().Be(image);
        itemWithImage.Text.Should().BeNull();

        using ToolStripMenuItem itemWithTextAndImage = new(text, image);
        itemWithTextAndImage.Text.Should().Be(text);
        itemWithTextAndImage.Image.Should().Be(image);
    }

    [WinFormsFact]
    public void ToolStripMenuItem_Ctor_WithTextImageOnClickName_ShouldInitializeCorrectly()
    {
        using Bitmap image = new(10, 10);
        string text = "Test Item";
        string name = "TestName";
        bool wasClicked = false;
        EventHandler onClick = (sender, e) => wasClicked = true;

        using ToolStripMenuItem item = new(text, image, onClick, name);

        item.Text.Should().Be(text);
        item.Image.Should().Be(image);
        item.Name.Should().Be(name);
        item.TestAccessor.Dynamic.OnClick(null);
        wasClicked.Should().BeTrue();
    }

    [WinFormsFact]
    public void ToolStripMenuItem_Ctor_WithTextImageOnClickShortcutKeys_ShouldInitializeCorrectly()
    {
        using Bitmap image = new(10, 10);
        string text = "Test Item";
        bool wasClicked = false;
        EventHandler onClick = (sender, e) => wasClicked = true;
        Keys shortcutKeys = Keys.Control | Keys.A;

        using ToolStripMenuItem item = new(text, image, onClick, shortcutKeys);

        item.Text.Should().Be(text);
        item.Image.Should().Be(image);
        item.TestAccessor.Dynamic.OnClick(null);
        wasClicked.Should().BeTrue();
        item.ShortcutKeys.Should().Be(shortcutKeys);
    }

    [WinFormsFact]
    public void ToolStripMenuItem_Ctor_TextImageDropDownItems_ShouldInitializeCorrectly()
    {
        using Bitmap image = new(10, 10);
        string text = "Test Item";
        ToolStripItem[] dropDownItems = [new ToolStripMenuItem("SubItem1"), new ToolStripMenuItem("SubItem2")];

        using ToolStripMenuItem item = new(text, image, dropDownItems);

        item.Text.Should().Be(text);
        item.Image.Should().Be(image);
        item.DropDownItems.Count.Should().Be(2);
        item.DropDownItems[0].Text.Should().Be("SubItem1");
        item.DropDownItems[1].Text.Should().Be("SubItem2");
    }

    [WinFormsFact]
    public void ToolStripMenuItem_MdiForm_ShouldReturnExpected()
    {
        Form? mdiForm1 = null;
        using ToolStripMenuItem itemWithoutMdiForm = new(mdiForm1!);

        itemWithoutMdiForm.MdiForm.Should().BeNull();
    }

    [WinFormsFact]
    public void ToolStripMenuItem_Clone_ShouldReturnExpected()
    {
        using ToolStripMenuItem original = new()
        {
            AccessibleName = "AccessibleName",
            AccessibleRole = AccessibleRole.MenuItem,
            Alignment = ToolStripItemAlignment.Right,
            AllowDrop = true,
            Anchor = AnchorStyles.Bottom,
            AutoSize = false,
            AutoToolTip = true,
            BackColor = Color.Red,
            BackgroundImage = new Bitmap(10, 10),
            BackgroundImageLayout = ImageLayout.Center,
            Checked = true,
            CheckOnClick = true,
            CheckState = CheckState.Checked,
            DisplayStyle = ToolStripItemDisplayStyle.Image,
            Dock = DockStyle.Bottom,
            DoubleClickEnabled = true,
            Enabled = false,
            Font = new Font("Arial", 12),
            ForeColor = Color.Blue,
            Image = new Bitmap(10, 10),
            ImageAlign = ContentAlignment.BottomCenter,
            ImageScaling = ToolStripItemImageScaling.None,
            ImageTransparentColor = Color.Green,
            Margin = new Padding(1),
            MergeAction = MergeAction.Append,
            MergeIndex = 1,
            Name = "Name",
            Overflow = ToolStripItemOverflow.Always,
            Padding = new Padding(2),
            RightToLeft = RightToLeft.Yes,
            ShortcutKeys = Keys.Control | Keys.A,
            ShowShortcutKeys = false,
            Tag = "Tag",
            Text = "Text",
            TextAlign = ContentAlignment.BottomRight,
            TextDirection = ToolStripTextDirection.Vertical90,
            TextImageRelation = TextImageRelation.ImageAboveText,
            ToolTipText = "ToolTipText",
            Visible = true,
            Size = new Size(100, 50)
        };

        using ToolStripMenuItem clone = original.Clone();

        clone.Should().NotBeSameAs(original);
        clone.AccessibleName.Should().Be(original.AccessibleName);
        clone.AccessibleRole.Should().Be(original.AccessibleRole);
        clone.Alignment.Should().Be(original.Alignment);
        clone.AllowDrop.Should().Be(original.AllowDrop);
        clone.Anchor.Should().Be(original.Anchor);
        clone.AutoSize.Should().Be(original.AutoSize);
        clone.AutoToolTip.Should().Be(original.AutoToolTip);
        clone.BackColor.Should().Be(original.BackColor);
        clone.BackgroundImage.Should().Be(original.BackgroundImage);
        clone.BackgroundImageLayout.Should().Be(original.BackgroundImageLayout);
        clone.Checked.Should().Be(original.Checked);
        clone.CheckOnClick.Should().Be(original.CheckOnClick);
        clone.CheckState.Should().Be(original.CheckState);
        clone.DisplayStyle.Should().Be(original.DisplayStyle);
        clone.Dock.Should().Be(original.Dock);
        clone.DoubleClickEnabled.Should().Be(original.DoubleClickEnabled);
        clone.Enabled.Should().Be(original.Enabled);
        clone.Font.Should().Be(original.Font);
        clone.ForeColor.Should().Be(original.ForeColor);
        clone.Image.Should().Be(original.Image);
        clone.ImageAlign.Should().Be(original.ImageAlign);
        clone.ImageScaling.Should().Be(original.ImageScaling);
        clone.ImageTransparentColor.Should().Be(original.ImageTransparentColor);
        clone.Margin.Should().Be(original.Margin);
        clone.MergeAction.Should().Be(original.MergeAction);
        clone.MergeIndex.Should().Be(original.MergeIndex);
        clone.Name.Should().Be(original.Name);
        clone.Overflow.Should().Be(original.Overflow);
        clone.Padding.Should().Be(original.Padding);
        clone.RightToLeft.Should().Be(original.RightToLeft);
        clone.ShortcutKeys.Should().Be(original.ShortcutKeys);
        clone.ShowShortcutKeys.Should().Be(original.ShowShortcutKeys);
        clone.Tag.Should().Be(original.Tag);
        clone.Text.Should().Be(original.Text);
        clone.TextAlign.Should().Be(original.TextAlign);
        clone.TextDirection.Should().Be(original.TextDirection);
        clone.TextImageRelation.Should().Be(original.TextImageRelation);
        clone.ToolTipText.Should().Be(original.ToolTipText);
        clone.Visible.Should().Be(original.Visible);
        clone.Size.Should().Be(original.Size);
    }

    [WinFormsFact]
    public void ToolStripMenuItem_SetDeviceDpi_ShouldUpdateDpiAndDisposeImages()
    {
        using ToolStripMenuItem item = new();
        dynamic accessor = item.TestAccessor.Dynamic;

        accessor.DeviceDpi = 96;

        accessor.t_indeterminateCheckedImage = new Bitmap(10, 10);
        accessor.t_checkedImage = new Bitmap(10, 10);

        accessor.DeviceDpi = 120;

        ((object)accessor.t_indeterminateCheckedImage).Should().BeNull();
        ((object)accessor.t_checkedImage).Should().BeNull();
    }

    [WinFormsFact]
    public void ToolStripMenuItem_CheckedChanged_InvokeHandler()
    {
        using ToolStripMenuItem item = new();
        bool eventCalled = false;
        EventHandler handler = (sender, e) => { eventCalled = true; };

        item.CheckedChanged += handler;

        item.Checked = true;
        eventCalled.Should().BeTrue();

        eventCalled = false;
        item.Checked = false;
        eventCalled.Should().BeTrue();
    }

    [WinFormsFact]
    public void ToolStripMenuItem_CheckStateChanged_InvokeHandler()
    {
        using ToolStripMenuItem item = new();
        bool eventInvoked = false;
        EventHandler handler = (sender, e) => { eventInvoked = true; };

        item.CheckStateChanged += handler;

        item.CheckState = CheckState.Checked;
        eventInvoked.Should().BeTrue();

        eventInvoked = false;
        item.CheckState = CheckState.Unchecked;
        eventInvoked.Should().BeTrue();
    }

    public static IEnumerable<TheoryDataRow<ContentAlignment, TextFormatFlags, RightToLeft, int>> TextAlign_Paint_TestData()
    {
        (ContentAlignment Alignment, TextFormatFlags Flags)[] alignments =
        [
            (ContentAlignment.TopLeft, TextFormatFlags.Top | TextFormatFlags.Left),
            (ContentAlignment.TopCenter, TextFormatFlags.Top | TextFormatFlags.HorizontalCenter),
            (ContentAlignment.TopRight, TextFormatFlags.Top | TextFormatFlags.Right),
            (ContentAlignment.MiddleLeft, TextFormatFlags.VerticalCenter | TextFormatFlags.Left),
            (ContentAlignment.MiddleCenter, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter),
            (ContentAlignment.MiddleRight, TextFormatFlags.VerticalCenter | TextFormatFlags.Right),
            (ContentAlignment.BottomLeft, TextFormatFlags.Bottom | TextFormatFlags.Left),
            (ContentAlignment.BottomCenter, TextFormatFlags.Bottom | TextFormatFlags.HorizontalCenter),
            (ContentAlignment.BottomRight, TextFormatFlags.Bottom | TextFormatFlags.Right)
        ];

        foreach (var (alignment, flags) in alignments)
        {
            foreach (RightToLeft rightToLeft in new[] { RightToLeft.No, RightToLeft.Yes })
            {
                // Leaf, visible shortcut, submenu (shortcut suppressed), and hidden shortcut.
                for (int scenario = 0; scenario < 4; scenario++)
                {
                    yield return new(alignment, flags, rightToLeft, scenario);
                }
            }
        }
    }

    [WinFormsTheory]
    [MemberData(nameof(TextAlign_Paint_TestData))]
    public void ToolStripMenuItem_TextAlign_Paint_UsesAlignmentAndSeparateColumns(
        ContentAlignment alignment, TextFormatFlags expectedFlags, RightToLeft rightToLeft, int scenario)
    {
        using ToolStripMenuItem parent = new() { RightToLeft = rightToLeft };
        using ToolStripMenuItem item = new("File")
        {
            RightToLeft = rightToLeft,
            TextAlign = alignment,
            ShortcutKeys = scenario == 0 ? Keys.None : Keys.Control | Keys.F,
            ShowShortcutKeys = scenario != 3
        };
        parent.DropDownItems.Add(item);
        if (scenario == 2)
        {
            item.DropDownItems.Add("Child");
        }

        var menu = Assert.IsType<ToolStripDropDownMenu>(parent.DropDown);
        List<ToolStripItemTextRenderEventArgs> draws = PaintMenuItem(item);
        ToolStripItemTextRenderEventArgs label = draws[0];
        label.Text.Should().Be(item.Text);
        const TextFormatFlags alignmentMask = TextFormatFlags.HorizontalCenter | TextFormatFlags.Right
            | TextFormatFlags.VerticalCenter | TextFormatFlags.Bottom;
        (label.TextFormat & alignmentMask).Should().Be(expectedFlags);
        label.TextFormat.HasFlag(TextFormatFlags.RightToLeft).Should().Be(rightToLeft == RightToLeft.Yes);
        label.TextRectangle.Top.Should().Be(menu.TextRectangle.Top);
        label.TextRectangle.Bottom.Should().Be(menu.TextRectangle.Bottom);

        if (scenario == 1)
        {
            draws.Should().HaveCount(2);
            ToolStripItemTextRenderEventArgs shortcut = draws[1];
            shortcut.Text.Should().Be(item.GetShortcutText());
            shortcut.TextRectangle.Width.Should().Be(item.GetShortcutTextSize().Width);
            shortcut.TextRectangle.IntersectsWith(label.TextRectangle).Should().BeFalse();
            TextFormatFlags shortcutAlignment = TextFormatFlags.VerticalCenter
                | (rightToLeft == RightToLeft.Yes ? TextFormatFlags.Left : TextFormatFlags.Right);
            (shortcut.TextFormat & alignmentMask).Should().Be(shortcutAlignment);
            if (rightToLeft == RightToLeft.Yes)
            {
                shortcut.TextRectangle.Left.Should().Be(menu.TextRectangle.Left);
                (label.TextRectangle.Left - shortcut.TextRectangle.Right).Should().BeGreaterThan(0);
                label.TextRectangle.Right.Should().Be(menu.TextRectangle.Right);
            }
            else
            {
                shortcut.TextRectangle.Right.Should().Be(menu.TextRectangle.Right);
                (shortcut.TextRectangle.Left - label.TextRectangle.Right).Should().BeGreaterThan(0);
                label.TextRectangle.Left.Should().Be(menu.TextRectangle.Left);
            }
        }
        else if (scenario == 2)
        {
            draws.Should().ContainSingle();
            label.TextRectangle.Should().Be(menu.TextRectangle);
        }
        else
        {
            draws.Where(draw => !string.IsNullOrEmpty(draw.Text)).Should().ContainSingle();
            label.TextRectangle.Left.Should().Be(Math.Min(menu.TextRectangle.Left, menu.ArrowRectangle.Left));
            label.TextRectangle.Right.Should().Be(Math.Max(menu.TextRectangle.Right, menu.ArrowRectangle.Right));
            label.TextRectangle.Width.Should().BeGreaterThan(menu.TextRectangle.Width);
        }
    }

    [WinFormsTheory]
    [InlineData(RightToLeft.No, false, false)]
    [InlineData(RightToLeft.Yes, false, false)]
    [InlineData(RightToLeft.No, true, false)]
    [InlineData(RightToLeft.Yes, true, false)]
    [InlineData(RightToLeft.No, false, true)]
    [InlineData(RightToLeft.Yes, false, true)]
    [InlineData(RightToLeft.No, true, true)]
    [InlineData(RightToLeft.Yes, true, true)]
    public void ToolStripMenuItem_TextAlign_Unset_PreservesLeadingEdge(
        RightToLeft rightToLeft, bool hasShortcut, bool fixedSize)
    {
        using ToolStripMenuItem parent = new() { RightToLeft = rightToLeft };
        using ToolStripMenuItem shortItem = new("File")
        {
            RightToLeft = rightToLeft,
            ShortcutKeys = hasShortcut ? Keys.Control | Keys.F : Keys.None
        };
        using ToolStripMenuItem longItem = new("A much longer menu label") { RightToLeft = rightToLeft };
        parent.DropDownItems.AddRange([shortItem, longItem]);
        var menu = Assert.IsType<ToolStripDropDownMenu>(parent.DropDown);
        if (fixedSize)
        {
            menu.AutoSize = false;
            menu.Size = new Size(350, 250);
            foreach (ToolStripMenuItem item in new[] { shortItem, longItem })
            {
                item.AutoSize = false;
                item.Size = new Size(300, 100);
            }
        }

        TextFormatFlags expectedAlignment = TextFormatFlags.VerticalCenter
            | (rightToLeft == RightToLeft.Yes ? TextFormatFlags.Right : TextFormatFlags.Left);
        const TextFormatFlags alignmentMask = TextFormatFlags.HorizontalCenter | TextFormatFlags.Right
            | TextFormatFlags.VerticalCenter | TextFormatFlags.Bottom;

        foreach (ToolStripMenuItem item in new[] { shortItem, longItem })
        {
            List<ToolStripItemTextRenderEventArgs> draws = PaintMenuItem(item);
            ToolStripItemTextRenderEventArgs label = draws[0];
            item.TextAlign.Should().Be(ContentAlignment.MiddleCenter);
            (label.TextFormat & alignmentMask).Should().Be(expectedAlignment);
            label.TextRectangle.Should().Be(menu.TextRectangle);
            if (item.ShortcutKeys != Keys.None)
            {
                draws[1].TextRectangle.Should().Be(menu.TextRectangle);
            }
        }
    }

    [WinFormsFact]
    public void ToolStripMenuItem_TextAlign_Paint_ReparentedByCheckRenderer_StopsPaintingOldMenu()
    {
        using ToolStripMenuItem parent = new();
        using ToolStrip target = new();
        using ToolStripMenuItem item = new("File")
        {
            Checked = true,
            ShortcutKeys = Keys.Control | Keys.F,
            TextAlign = ContentAlignment.MiddleRight
        };
        parent.DropDownItems.Add(item);

        List<ToolStripItemTextRenderEventArgs> draws = PaintMenuItem(
            item, renderer => renderer.RenderItemCheck += (_, _) => item.Owner = target);

        item.Owner.Should().BeSameAs(target);
        draws.Should().BeEmpty();
    }

    [WinFormsTheory]
    [InlineData(false, RightToLeft.No)]
    [InlineData(false, RightToLeft.Yes)]
    [InlineData(true, RightToLeft.No)]
    [InlineData(true, RightToLeft.Yes)]
    public void ToolStripMenuItem_TextAlign_Clone_PreservesUnsetOrExplicitCenter(bool setAlignment, RightToLeft rightToLeft)
    {
        using ToolStripMenuItem original = new("File") { RightToLeft = rightToLeft };
        using ToolStripMenuItem parent = new() { RightToLeft = rightToLeft };
        parent.DropDownItems.Add(original);
        PaintMenuItem(original);
        if (setAlignment)
        {
            original.TextAlign = ContentAlignment.MiddleCenter;
        }

        using ToolStripMenuItem clone = original.Clone();
        parent.DropDownItems.Add(clone);
        TextFormatFlags expected = setAlignment
            ? TextFormatFlags.HorizontalCenter
            : rightToLeft == RightToLeft.Yes ? TextFormatFlags.Right : TextFormatFlags.Left;
        const TextFormatFlags horizontalMask = TextFormatFlags.HorizontalCenter | TextFormatFlags.Right;
        foreach (ToolStripMenuItem item in new[] { original, clone })
        {
            ToolStripItemTextRenderEventArgs label = PaintMenuItem(item)[0];
            (label.TextFormat & horizontalMask).Should().Be(expected);
        }
    }

    [WinFormsTheory]
    [InlineData(RightToLeft.No)]
    [InlineData(RightToLeft.Yes)]
    public void ToolStripMenuItem_TextAlign_ExplicitCenter_Serializes(RightToLeft rightToLeft)
    {
        using ToolStripMenuItem parent = new() { RightToLeft = rightToLeft };
        using ToolStripMenuItem item = new("File") { RightToLeft = rightToLeft };
        using ToolStripMenuItem restored = new("File") { RightToLeft = rightToLeft };
        parent.DropDownItems.AddRange([item, restored]);
        PropertyDescriptor property = TypeDescriptor.GetProperties(item)[nameof(item.TextAlign)]!;
        property.ShouldSerializeValue(item).Should().BeFalse();
        property.CanResetValue(item).Should().BeFalse();

        item.TextAlign = ContentAlignment.MiddleCenter;

        property.ShouldSerializeValue(item).Should().BeTrue();
        property.CanResetValue(item).Should().BeTrue();
        property.SetValue(restored, property.GetValue(item));
        ToolStripItemTextRenderEventArgs expected = PaintMenuItem(item)[0];
        ToolStripItemTextRenderEventArgs actual = PaintMenuItem(restored)[0];
        actual.TextFormat.Should().Be(expected.TextFormat);
        actual.TextRectangle.Should().Be(expected.TextRectangle);
    }

    [WinFormsTheory]
    [InlineData(RightToLeft.No, ContentAlignment.MiddleCenter)]
    [InlineData(RightToLeft.Yes, ContentAlignment.MiddleCenter)]
    [InlineData(RightToLeft.No, ContentAlignment.MiddleRight)]
    [InlineData(RightToLeft.Yes, ContentAlignment.MiddleRight)]
    public void ToolStripMenuItem_TextAlign_Reset_RestoresUnsetBehavior(RightToLeft rightToLeft, ContentAlignment alignment)
    {
        using ToolStripMenuItem parent = new() { RightToLeft = rightToLeft };
        using ToolStripMenuItem item = new("File") { RightToLeft = rightToLeft };
        parent.DropDownItems.Add(item);
        ToolStripItemTextRenderEventArgs expected = PaintMenuItem(item)[0];
        PropertyDescriptor property = TypeDescriptor.GetProperties(item)[nameof(item.TextAlign)]!;
        item.TextAlign = alignment;
        PaintMenuItem(item);

        property.ResetValue(item);

        item.TextAlign.Should().Be(ContentAlignment.MiddleCenter);
        property.ShouldSerializeValue(item).Should().BeFalse();
        property.CanResetValue(item).Should().BeFalse();
        ToolStripItemTextRenderEventArgs actual = PaintMenuItem(item)[0];
        actual.TextFormat.Should().Be(expected.TextFormat);
        actual.TextRectangle.Should().Be(expected.TextRectangle);
        property.ResetValue(item);
        property.ShouldSerializeValue(item).Should().BeFalse();
        PaintMenuItem(item)[0].TextFormat.Should().Be(expected.TextFormat);
        parent.DropDown.IsHandleCreated.Should().BeFalse();
    }

    [WinFormsFact]
    public void ToolStripMenuItem_TextAlign_Reset_RespectsAlignmentSetByLayoutHandler()
    {
        using ToolStripMenuItem parent = new();
        using ToolStripMenuItem item = new("File") { TextAlign = ContentAlignment.MiddleRight };
        parent.DropDownItems.Add(item);
        PropertyDescriptor property = TypeDescriptor.GetProperties(item)[nameof(item.TextAlign)]!;
        bool reassigned = false;
        parent.DropDown.Layout += (_, e) =>
        {
            if (!reassigned && e.AffectedProperty == nameof(item.TextAlign))
            {
                reassigned = true;
                item.TextAlign = ContentAlignment.MiddleCenter;
            }
        };

        property.ResetValue(item);

        reassigned.Should().BeTrue();
        property.ShouldSerializeValue(item).Should().BeTrue();
        PaintMenuItem(item)[0].TextFormat.HasFlag(TextFormatFlags.HorizontalCenter).Should().BeTrue();
    }

    [WinFormsTheory]
    [MemberData(nameof(TextAlign_Paint_TestData))]
    public void ToolStripMenuItem_TextAlign_FixedSize_UsesItemBounds(
        ContentAlignment alignment, TextFormatFlags expectedFlags, RightToLeft rightToLeft, int scenario)
    {
        using Bitmap image = new(16, 16);
        using ToolStripMenuItem parent = new() { RightToLeft = rightToLeft };
        using ToolStripMenuItem item = new("File")
        {
            RightToLeft = rightToLeft,
            TextAlign = alignment,
            ShortcutKeys = scenario == 0 ? Keys.None : Keys.Control | Keys.F,
            ShowShortcutKeys = scenario != 3,
            Image = image,
            Checked = true
        };
        parent.DropDownItems.Add(item);
        if (scenario == 2)
        {
            item.DropDownItems.Add("Child");
        }

        var menu = Assert.IsType<ToolStripDropDownMenu>(parent.DropDown);
        menu.ShowCheckMargin = true;
        Rectangle imageRectangle = Rectangle.Empty;
        Rectangle checkRectangle = Rectangle.Empty;
        Rectangle arrowRectangle = Rectangle.Empty;
        void CaptureRectangles(ToolStripSystemRenderer renderer)
        {
            renderer.RenderItemImage += (_, e) => imageRectangle = e.ImageRectangle;
            renderer.RenderItemCheck += (_, e) => checkRectangle = e.ImageRectangle;
            renderer.RenderArrow += (_, e) => arrowRectangle = e.ArrowRectangle;
        }

        List<ToolStripItemTextRenderEventArgs> original = PaintMenuItem(item, CaptureRectangles);
        Size originalSize = item.Size;
        Rectangle originalImage = imageRectangle;
        Rectangle originalCheck = checkRectangle;
        Rectangle originalArrow = arrowRectangle;
        const int ExtraWidth = 100;
        const int ExtraHeight = 60;
        menu.AutoSize = false;
        menu.Size += new Size(ExtraWidth, ExtraHeight);
        item.AutoSize = false;
        item.Size += new Size(ExtraWidth, ExtraHeight);

        List<ToolStripItemTextRenderEventArgs> resized = PaintMenuItem(item, CaptureRectangles);

        item.Size.Should().Be(originalSize + new Size(ExtraWidth, ExtraHeight));
        Rectangle expectedLabel = original[0].TextRectangle;
        expectedLabel.Size += new Size(ExtraWidth, ExtraHeight);
        resized[0].TextRectangle.Should().Be(expectedLabel);
        const TextFormatFlags alignmentMask = TextFormatFlags.HorizontalCenter | TextFormatFlags.Right
            | TextFormatFlags.VerticalCenter | TextFormatFlags.Bottom;
        (resized[0].TextFormat & alignmentMask).Should().Be(expectedFlags);
        if (scenario == 1)
        {
            Rectangle expectedShortcut = original[1].TextRectangle;
            if (rightToLeft == RightToLeft.No)
            {
                expectedShortcut.X += ExtraWidth;
            }

            expectedShortcut.Height += ExtraHeight;
            resized[1].TextRectangle.Should().Be(expectedShortcut);
            resized[0].TextRectangle.IntersectsWith(resized[1].TextRectangle).Should().BeFalse();
        }

        int imageOffset = rightToLeft == RightToLeft.Yes ? ExtraWidth : 0;
        imageRectangle.X.Should().Be(originalImage.X + imageOffset);
        checkRectangle.X.Should().Be(originalCheck.X + imageOffset);
        imageRectangle.IntersectsWith(resized[0].TextRectangle).Should().BeFalse();
        checkRectangle.IntersectsWith(resized[0].TextRectangle).Should().BeFalse();
        if (scenario == 2)
        {
            int arrowOffset = rightToLeft == RightToLeft.No ? ExtraWidth : 0;
            arrowRectangle.X.Should().Be(originalArrow.X + arrowOffset);
            arrowRectangle.IntersectsWith(resized[0].TextRectangle).Should().BeFalse();
        }
    }

    [WinFormsTheory]
    [InlineData(RightToLeft.No, false)]
    [InlineData(RightToLeft.Yes, false)]
    [InlineData(RightToLeft.No, true)]
    [InlineData(RightToLeft.Yes, true)]
    public void ToolStripMenuItem_TextAlign_FixedSize_FitsVisibleAutoSizedDropDown(RightToLeft rightToLeft, bool hasShortcut)
    {
        using Bitmap image = new(16, 16);
        using ToolStripMenuItem parent = new() { RightToLeft = rightToLeft };
        using ToolStripMenuItem item = new("File")
        {
            AutoSize = false,
            Size = new Size(150, 30),
            Image = image,
            RightToLeft = rightToLeft,
            TextAlign = rightToLeft == RightToLeft.No ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft,
            ShortcutKeys = hasShortcut ? Keys.Control | Keys.F : Keys.None
        };
        parent.DropDownItems.Add(item);
        ToolStripDropDown popup = parent.DropDown;
        popup.AutoClose = false;
        ToolStripSystemRenderer renderer = new();
        List<Rectangle> textBounds = [];
        Rectangle labelBounds = Rectangle.Empty;
        Rectangle imageMargin = Rectangle.Empty;
        Rectangle imageBounds = Rectangle.Empty;
        renderer.RenderImageMargin += (_, e) => imageMargin = e.AffectedBounds;
        renderer.RenderItemImage += (_, e) =>
        {
            if (e.Item == item)
            {
                imageBounds = e.ImageRectangle;
                imageBounds.Offset(item.Bounds.Location);
            }
        };
        renderer.RenderItemText += (_, e) =>
        {
            if (e.Item == item && !string.IsNullOrEmpty(e.Text))
            {
                Rectangle bounds = e.TextRectangle;
                bounds.Offset(item.Bounds.Location);
                textBounds.Add(bounds);
                if (e.Text == item.Text)
                {
                    labelBounds = bounds;
                }
            }
        };
        popup.Renderer = renderer;
        popup.Show(Point.Empty);

        try
        {
            popup.Visible.Should().BeTrue();
            popup.AutoSize.Should().BeTrue();
            using Bitmap bitmap = new(popup.Width, popup.Height);
            popup.DrawToBitmap(bitmap, popup.ClientRectangle);

            popup.ClientRectangle.Contains(item.Bounds).Should().BeTrue();
            textBounds.Distinct().Should().HaveCount(hasShortcut ? 2 : 1);
            textBounds.Should().OnlyContain(bounds => popup.ClientRectangle.Contains(bounds));
            labelBounds.Width.Should().BeGreaterThan(0);
            imageBounds.Width.Should().BeGreaterThan(0);
            imageMargin.Contains(imageBounds).Should().BeTrue();

            item.DisplayStyle = ToolStripItemDisplayStyle.Image;
            using Bitmap withoutText = new(popup.Width, popup.Height);
            popup.DrawToBitmap(withoutText, popup.ClientRectangle);
            HasDifferentPixels(bitmap, withoutText, labelBounds).Should().BeTrue();

            int originalWidth = popup.Width;
            using ToolStripMenuItem hiddenItem = new()
            {
                Available = false,
                AutoSize = false,
                Size = new Size(250, 30)
            };
            popup.Items.Add(hiddenItem);
            popup.Width.Should().Be(originalWidth);

            item.Width += 30;
            popup.ClientRectangle.Contains(item.Bounds).Should().BeTrue();
            popup.Width.Should().BeGreaterThan(originalWidth);
            item.Width -= 30;
            popup.Width.Should().Be(originalWidth);
        }
        finally
        {
            popup.Close();
        }
    }

    [WinFormsTheory]
    [InlineData(30)]
    [InlineData(60)]
    public void ToolStripMenuItem_TextAlign_VerticalAlignment_MovesRenderedText(int rowHeight)
    {
        using Font font = new("Segoe UI", 13, GraphicsUnit.Pixel);
        using ToolStripMenuItem parent = new();
        using ToolStripMenuItem item = new("File")
        {
            AutoSize = false,
            Size = new Size(150, rowHeight),
            Font = font
        };
        parent.DropDownItems.Add(item);
        ToolStripDropDown popup = parent.DropDown;
        popup.AutoClose = false;
        popup.Renderer = new ToolStripSystemRenderer();
        popup.Show(Point.Empty);

        try
        {
            item.DisplayStyle = ToolStripItemDisplayStyle.None;
            using Bitmap background = new(popup.Width, popup.Height);
            popup.DrawToBitmap(background, popup.ClientRectangle);
            item.DisplayStyle = ToolStripItemDisplayStyle.Text;

            int PaintAndFindFirstTextRow(ContentAlignment alignment)
            {
                item.TextAlign = alignment;
                using Bitmap rendered = new(popup.Width, popup.Height);
                popup.DrawToBitmap(rendered, popup.ClientRectangle);
                Rectangle bounds = item.Bounds;
                for (int y = bounds.Top; y < bounds.Bottom; y++)
                {
                    if (HasDifferentPixels(rendered, background, new Rectangle(bounds.Left, y, bounds.Width, 1)))
                    {
                        return y;
                    }
                }

                throw new InvalidOperationException($"No text pixels found for {alignment}.");
            }

            int top = PaintAndFindFirstTextRow(ContentAlignment.TopRight);
            int middle = PaintAndFindFirstTextRow(ContentAlignment.MiddleRight);
            int bottom = PaintAndFindFirstTextRow(ContentAlignment.BottomRight);
            middle.Should().BeGreaterThan(top);
            bottom.Should().BeGreaterThan(middle);
        }
        finally
        {
            popup.Close();
        }
    }

    private static bool HasDifferentPixels(Bitmap first, Bitmap second, Rectangle bounds)
    {
        for (int y = bounds.Top; y < bounds.Bottom; y++)
        {
            for (int x = bounds.Left; x < bounds.Right; x++)
            {
                if (first.GetPixel(x, y) != second.GetPixel(x, y))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static List<ToolStripItemTextRenderEventArgs> PaintMenuItem(
        ToolStripMenuItem item, Action<ToolStripSystemRenderer>? configureRenderer = null)
    {
        ToolStrip owner = item.Owner!;
        List<ToolStripItemTextRenderEventArgs> draws = [];
        ToolStripSystemRenderer renderer = new();
        renderer.RenderItemText += (sender, e) => draws.Add(e);
        configureRenderer?.Invoke(renderer);
        owner.Renderer = renderer;
        owner.PerformLayout();
        using Bitmap bitmap = new(owner.Width, owner.Height);
        using Graphics graphics = Graphics.FromImage(bitmap);
        using PaintEventArgs e = new(graphics, item.Bounds);
        item.TestAccessor.Dynamic.OnPaint(e);

        return draws;
    }

    public static TheoryData<bool, CheckState, CheckState> PerformClick_CheckOnClick_TheoryData() => new()
    {
        { true, CheckState.Unchecked, CheckState.Checked },
        { true, CheckState.Checked, CheckState.Unchecked },
        { true, CheckState.Indeterminate, CheckState.Unchecked },
        { false, CheckState.Checked, CheckState.Checked }
    };

    [WinFormsTheory]
    [MemberData(nameof(PerformClick_CheckOnClick_TheoryData))]
    public void ToolStripMenuItem_PerformClick_CheckOnClick_UpdatesCheckStateBeforeExecutingCommand(bool checkOnClick, CheckState initialState, CheckState expectedState)
    {
        // Activating a bound menu item applies CheckOnClick before the command runs, so the command
        // observes the new check state and receives the CommandParameter.
        using ToolStripMenuItem item = new()
        {
            CheckOnClick = checkOnClick,
            CheckState = initialState,
            CommandParameter = "parameter"
        };

        int clickCount = 0;
        List<(object? Parameter, CheckState State)> executions = [];
        item.Click += (sender, e) => clickCount++;
        item.Command = new RelayCommand(parameter => executions.Add((parameter, item.CheckState)));

        item.PerformClick();

        item.CheckState.Should().Be(expectedState);
        clickCount.Should().Be(1);
        executions.Should().Equal(("parameter", expectedState));
    }

    [WinFormsFact]
    public void ToolStripMenuItem_PerformClick_CommandCannotExecute_DoesNotClickToggleOrExecute()
    {
        // A menu item bound to a command that cannot execute is disabled and ignores activation
        // until the command reports that it can execute again.
        bool canExecute = false;
        List<object?> executeParameters = [];
        RelayCommand command = new(executeParameters.Add, parameter => canExecute);
        using ToolStripMenuItem dropDownOwner = new();
        using ToolStripMenuItem item = new() { CheckOnClick = true, CommandParameter = "menu" };
        dropDownOwner.DropDownItems.Add(item);

        int clickCount = 0;
        int canExecuteChangedCount = 0;
        item.Click += (sender, e) => clickCount++;
        item.CommandCanExecuteChanged += (sender, e) => canExecuteChangedCount++;
        item.Command = command;

        item.Enabled.Should().BeFalse();
        item.PerformClick();
        clickCount.Should().Be(0);
        executeParameters.Should().BeEmpty();
        item.Checked.Should().BeFalse();

        canExecute = true;
        command.RaiseCanExecuteChanged();

        canExecuteChangedCount.Should().Be(1);
        item.Enabled.Should().BeTrue();
        item.PerformClick();
        clickCount.Should().Be(1);
        executeParameters.Should().Equal("menu");
        item.Checked.Should().BeTrue();

        // Hiding the item makes it unavailable, so activation is ignored again.
        item.Available = false;
        item.PerformClick();
        clickCount.Should().Be(1);
        executeParameters.Should().Equal("menu");
        item.Checked.Should().BeTrue();
    }

    [WinFormsFact]
    public void ToolStripMenuItem_PerformClick_OwnerDisabled_DoesNotClickToggleOrExecute()
    {
        // A menu item whose owning drop-down is disabled ignores activation even though
        // it is available and its command can execute.
        int executeCount = 0;
        using ToolStripMenuItem dropDownOwner = new();
        using ToolStripMenuItem item = new() { CheckOnClick = true };
        dropDownOwner.DropDownItems.Add(item);

        int clickCount = 0;
        item.Click += (sender, e) => clickCount++;
        item.Command = new RelayCommand(parameter => executeCount++);
        item.Enabled.Should().BeTrue();

        dropDownOwner.DropDown.Enabled = false;

        item.Enabled.Should().BeFalse();
        item.PerformClick();
        clickCount.Should().Be(0);
        executeCount.Should().Be(0);
        item.CheckState.Should().Be(CheckState.Unchecked);
    }

    private class SubToolStripMenuItem : ToolStripMenuItem
    {
        public SubToolStripMenuItem() : base()
        {
        }

        public SubToolStripMenuItem(string text, Image image, EventHandler onClick) : base(text, image, onClick)
        {
        }

        public SubToolStripMenuItem(string text, Image image, EventHandler onClick, string name) : base(text, image, onClick, name)
        {
        }

        public SubToolStripMenuItem(string text, Image image, params ToolStripItem[] dropDownItems) : base(text, image, dropDownItems)
        {
        }

        internal SubToolStripMenuItem(HMENU hmenu, int nativeMenuCommandId, IWin32Window targetWindow) : base(hmenu, nativeMenuCommandId, targetWindow)
        {
        }

        public new bool CanRaiseEvents => base.CanRaiseEvents;

        public new bool DefaultAutoToolTip => base.DefaultAutoToolTip;

        public new ToolStripItemDisplayStyle DefaultDisplayStyle => base.DefaultDisplayStyle;

        public new Padding DefaultMargin => base.DefaultMargin;

        public new Padding DefaultPadding => base.DefaultPadding;

        public new Size DefaultSize => base.DefaultSize;

        public new bool DesignMode => base.DesignMode;

        public new bool DismissWhenClicked => base.DismissWhenClicked;

        public new EventHandlerList Events => base.Events;

        public new ToolStrip Parent
        {
            get => base.Parent!;
            set => base.Parent = value;
        }

        public new bool ShowKeyboardCues => base.ShowKeyboardCues;

        public new AccessibleObject CreateAccessibilityInstance() => base.CreateAccessibilityInstance();

        public new ToolStripDropDown CreateDefaultDropDown() => base.CreateDefaultDropDown();
    }
}
