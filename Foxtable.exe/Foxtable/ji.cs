using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using C1.Framework;
using C1.Win.C1Command;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using C1.Win.C1Ribbon;
using C1.Win.C1Themes;
using Foxtable.My;
using Foxtable.RibbonMenu;
using Foxtable.Syscmd;
using Foxtable.WinForm;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;

namespace Foxtable
{
	// Token: 0x0200036B RID: 875
	[DesignerGenerated]
	internal partial class ji : C1RibbonForm
	{
		// Token: 0x06003735 RID: 14133 RVA: 0x001835C4 File Offset: 0x001817C4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (!A_0 || this.o_0o_0.o0O__O0. == null)
				{
					goto IL_21;
				}
				IL_14:
				num2 = 3;
				this.o_0o_0.o0O__O0..Dispose();
				IL_21:
				num2 = 4;
				base.Dispose(A_0);
				IL_2A:
				goto IL_8D;
				IL_2C:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_4E:
				goto IL_82;
				IL_50:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_60:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_50;
			}
			IL_82:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_8D:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003736 RID: 14134 RVA: 0x00183678 File Offset: 0x00181878
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_0o_0.o0O__O0. = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ji));
			C1TopicPage c1TopicPage = new C1TopicPage();
			C1TopicLink c1TopicLink = new C1TopicLink();
			C1TopicLink c1TopicLink2 = new C1TopicLink();
			C1TopicLink c1TopicLink3 = new C1TopicLink();
			C1TopicLink c1TopicLink4 = new C1TopicLink();
			C1TopicLink c1TopicLink5 = new C1TopicLink();
			C1TopicPage c1TopicPage2 = new C1TopicPage();
			C1TopicLink c1TopicLink6 = new C1TopicLink();
			C1TopicLink c1TopicLink7 = new C1TopicLink();
			C1TopicPage c1TopicPage3 = new C1TopicPage();
			C1TopicLink c1TopicLink8 = new C1TopicLink();
			C1TopicLink c1TopicLink9 = new C1TopicLink();
			this.o0__0.oo0.(new ImageList(this.o_0o_0.o0O__O0.));
			this.OOOo_O.o_.(new C1Ribbon());
			this.O0_oO0._00___.(new RibbonApplicationMenu());
			this.O0_oO0._00___.(new RibbonBottomToolBar());
			this.O0_oO0._00___.(new RibbonConfigToolBar());
			this.O0_oO0._00___.(new RibbonQat());
			this.O0_oO0._00___.(new RibbonTab());
			this.O0_oO0._00___.(new RibbonGroup());
			this.o0__0.oo0.(new RibbonTopToolBar());
			this.OOOo_O.o_.(new C1StatusBar());
			this.oo0OoO.00_oo.(new RibbonLabel());
			this.O0_oO0._00___.(new RibbonProgressBar());
			this.o0O._0OoOoOo.(new RibbonLabel());
			this.O0_oO0._00___.(new RibbonLabel());
			this.o0__0.oo0.(new C1CommandDock());
			this.o0__0.oo0.(new o_o___O___oO());
			this.OOOo_O.o_.(new C1DockingTabPage());
			this.OOOo_O.o_.(new Ooo0());
			this.OOOo_O.o_.(new C1CommandHolder());
			this.o0__0.oo0.(new ToolTip(this.o_0o_0.o0O__O0.));
			this.o0__0.oo0.(new System.Windows.Forms.Timer(this.o_0o_0.o0O__O0.));
			this.o_._OO.(new System.Windows.Forms.Timer(this.o_0o_0.o0O__O0.));
			this.OOOo_O.o_.(new O_O_o_o_O_o());
			this.OOOo_O.o_.(new C1ThemeController());
			((ISupportInitialize)this.oOo_Oo.0Oooo.()).BeginInit();
			((ISupportInitialize)this.oO00_.O.()).BeginInit();
			((ISupportInitialize)this.OOOO_O00.__0.()).BeginInit();
			this.OOOO_O00.__0.().SuspendLayout();
			((ISupportInitialize)this.OOOO_O00.__0.()).BeginInit();
			this.OOOO_O00.__0.().SuspendLayout();
			this.oOo_Oo.0Oooo.().SuspendLayout();
			((ISupportInitialize)this.oO00_.O.()).BeginInit();
			((ISupportInitialize)this.oOo_Oo.0Oooo.()).BeginInit();
			((ISupportInitialize)this.oO00_.O.()).BeginInit();
			((ISupportInitialize)this.oO00_.O.()).BeginInit();
			base.SuspendLayout();
			this.o0_O._oO00_0O.().ImageStream = (ImageListStreamer)componentResourceManager.GetObject("TopicImageList.ImageStream");
			this.o0_O._oO00_0O.().TransparentColor = Color.Transparent;
			this.o0_O._oO00_0O.().Images.SetKeyName(0, "");
			this.o0_O._oO00_0O.().Images.SetKeyName(1, "");
			this.o0_O._oO00_0O.().Images.SetKeyName(2, "");
			this.o0_O._oO00_0O.().Images.SetKeyName(3, "");
			this.o0_O._oO00_0O.().Images.SetKeyName(4, "");
			this.o0_O._oO00_0O.().Images.SetKeyName(5, "Manul.ico");
			this.o0_O._oO00_0O.().Images.SetKeyName(6, "EmailSupport.ico");
			this.o0_O._oO00_0O.().Images.SetKeyName(7, "Telephone.ico");
			this.o0_O._oO00_0O.().Images.SetKeyName(8, "Accept32.ico");
			this.o0_O._oO00_0O.().Images.SetKeyName(9, "Demo.ico");
			this.oOo_Oo.0Oooo.().ApplicationMenuHolder = this.OOOO_O00.__0.();
			this.oOo_Oo.0Oooo.().AutoSizeElement = AutoSizeElement.Width;
			this.oOo_Oo.0Oooo.().BottomToolBarHolder = this.OOOO_O00.__0.();
			this.oOo_Oo.0Oooo.().ConfigToolBarHolder = this.OOOO_O00.__0.();
			this.oOo_Oo.0Oooo.().Font = new Font("宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.oOo_Oo.0Oooo.().Location = new Point(0, 0);
			this.oOo_Oo.0Oooo.().Margin = new Padding(3, 2, 3, 2);
			this.oOo_Oo.0Oooo.().Name = "C1Ribbon1";
			this.oOo_Oo.0Oooo.().QatHolder = this.OOOO_O00.__0.();
			this.oOo_Oo.0Oooo.().Size = new Size(932, 154);
			this.oOo_Oo.0Oooo.().Tabs.Add(this.OOOO_O00.__0.());
			this.oOo_Oo.0Oooo.().TopToolBarHolder = this.OOOO_O00.__0.();
			this.OOOO_O00.__0.().Name = "RibbonApplicationMenu1";
			this.OOOO_O00.__0.().Name = "RibbonBottomToolBar1";
			this.OOOO_O00.__0.().Name = "RibbonConfigToolBar1";
			this.OOOO_O00.__0.().MenuVisible = false;
			this.OOOO_O00.__0.().Name = "RibbonQat1";
			this.OOOO_O00.__0.().Groups.Add(this.OOOO_O00.__0.());
			this.OOOO_O00.__0.().Name = "RibbonTab1";
			this.OOOO_O00.__0.().Text = "Tab";
			this.OOOO_O00.__0.().Name = "RibbonGroup1";
			this.OOOO_O00.__0.().Text = "Group";
			this.OOOO_O00.__0.().Name = "RibbonTopToolBar1";
			this.oO00_.O.().AutoSizeElement = AutoSizeElement.Width;
			this.oO00_.O.().LeftPaneItems.Add(this.oO00_.O.());
			this.oO00_.O.().LeftPaneItems.Add(this.oO00_.O.());
			this.oO00_.O.().LeftPaneItems.Add(this.oO_0.O00O_.());
			this.oO00_.O.().Location = new Point(0, 613);
			this.oO00_.O.().Margin = new Padding(3, 2, 3, 2);
			this.oO00_.O.().Name = "C1StatusBar1";
			this.oO00_.O.().RightPaneItems.Add(this.Oo.OO___O_.());
			this.oO00_.O.().RightPaneWidth = 450;
			this.oO00_.O.().RightToLeft = RightToLeft.Yes;
			this.oO00_.O.().Size = new Size(932, 23);
			this.oO00_.O.().Name = "Message1";
			this.oO00_.O.().Text = "就绪";
			this.oO00_.O.().Name = "ProgressBar";
			this.oO00_.O.().Visible = false;
			this.oO_0.O00O_.().Name = "Message2";
			this.Oo.OO___O_.().Name = "Message3";
			this.OOOO_O00.__0.().AllowFloat = false;
			this.OOOO_O00.__0.().AutoDockBottom = false;
			this.OOOO_O00.__0.().AutoDockLeft = false;
			this.OOOO_O00.__0.().AutoDockRight = false;
			this.OOOO_O00.__0.().AutoDockTop = false;
			this.OOOO_O00.__0.().BackColor = Color.FromArgb(207, 221, 208);
			this.OOOO_O00.__0.().Controls.Add(this.OOOO_O00.__0.());
			this.OOOO_O00.__0.().Dock = DockStyle.Right;
			this.OOOO_O00.__0.().ForeColor = Color.Black;
			this.OOOO_O00.__0.().Id = 2;
			this.OOOO_O00.__0.().Location = new Point(620, 154);
			this.OOOO_O00.__0.().Margin = new Padding(0);
			this.OOOO_O00.__0.().Name = "RightDcokArea";
			this.OOOO_O00.__0.().Size = new Size(312, 459);
			this.oO00_.O.().SetTheme(this.OOOO_O00.__0.(), "(default)");
			this.OOOO_O00.__0.().Alignment = TabAlignment.Bottom;
			this.OOOO_O00.__0.().BorderStyle = BorderStyle.FixedSingle;
			this.OOOO_O00.__0.().CanAutoHide = true;
			this.OOOO_O00.__0.().CanCloseTabs = true;
			this.OOOO_O00.__0.().Controls.Add(this.oOo_Oo.0Oooo.());
			this.OOOO_O00.__0.().HotTrack = true;
			this.OOOO_O00.__0.().Location = new Point(0, 0);
			this.OOOO_O00.__0.().Margin = new Padding(0);
			this.OOOO_O00.__0.().Name = "RightDockTab";
			this.OOOO_O00.__0.().ShowCaption = true;
			this.OOOO_O00.__0.().ShowSingleTab = false;
			this.OOOO_O00.__0.().Size = new Size(312, 459);
			this.OOOO_O00.__0.().SplitterWidth = 1;
			this.OOOO_O00.__0.().TabIndex = 0;
			this.OOOO_O00.__0.().TabsCanFocus = false;
			this.OOOO_O00.__0.().TabSizeMode = TabSizeModeEnum.Fit;
			this.OOOO_O00.__0.().TabsSpacing = 2;
			this.oO00_.O.().SetTheme(this.OOOO_O00.__0.(), "(default)");
			this.OOOO_O00.__0.().VisualStyle = C1.Win.C1Command.VisualStyle.Office2010Blue;
			this.OOOO_O00.__0.().VisualStyleBase = C1.Win.C1Command.VisualStyle.Office2010Blue;
			this.oOo_Oo.0Oooo.().CaptionVisible = true;
			this.oOo_Oo.0Oooo.().Controls.Add(this.oO00_.O.());
			this.oOo_Oo.0Oooo.().Location = new Point(2, 1);
			this.oOo_Oo.0Oooo.().Name = "C1DockingTabPage1";
			this.oOo_Oo.0Oooo.().Size = new Size(309, 457);
			this.oOo_Oo.0Oooo.().TabIndex = 0;
			this.oOo_Oo.0Oooo.().Text = "开始工作";
			this.oO00_.O.().AutoScrollMinSize = new Size(0, 334);
			this.oO00_.O.().Dock = DockStyle.Fill;
			this.oO00_.O.().ImageList = this.o0_O._oO00_0O.();
			this.oO00_.O.().Location = new Point(0, 23);
			this.oO00_.O.().Name = "C1TopicBar1";
			this.oO00_.O.().Padding = new Padding(13, 11, 13, 11);
			this.oO00_.O.().PagePadding = new Padding(10);
			c1TopicPage.ImageList = this.o0_O._oO00_0O.();
			c1TopicLink.ImageIndex = 5;
			c1TopicLink.Tag = "Help";
			c1TopicLink.Text = "使用指南";
			c1TopicLink2.ImageIndex = 3;
			c1TopicLink2.Tag = "Home";
			c1TopicLink2.Text = "访问主页";
			c1TopicLink3.ImageIndex = 4;
			c1TopicLink3.Tag = "BBS";
			c1TopicLink3.Text = "用户交流";
			c1TopicLink4.ImageIndex = 6;
			c1TopicLink4.Tag = "Feedback";
			c1TopicLink4.Text = "意见反馈";
			c1TopicLink5.ImageIndex = 7;
			c1TopicLink5.Tag = "Order";
			c1TopicLink5.Text = "联系我们";
			c1TopicPage.Links.Add(c1TopicLink);
			c1TopicPage.Links.Add(c1TopicLink2);
			c1TopicPage.Links.Add(c1TopicLink3);
			c1TopicPage.Links.Add(c1TopicLink4);
			c1TopicPage.Links.Add(c1TopicLink5);
			c1TopicPage.Text = "支持";
			c1TopicPage2.ImageList = this.o0_O._oO00_0O.();
			c1TopicLink6.ImageIndex = 0;
			c1TopicLink6.Tag = "Demo";
			c1TopicLink6.Text = "基本功能演示";
			c1TopicLink7.ImageIndex = 9;
			c1TopicLink7.Tag = "presentation";
			c1TopicLink7.Text = "基本功能介绍";
			c1TopicPage2.Links.Add(c1TopicLink6);
			c1TopicPage2.Links.Add(c1TopicLink7);
			c1TopicPage2.Text = "演示";
			c1TopicPage3.ImageList = this.o0_O._oO00_0O.();
			c1TopicLink8.ImageIndex = 1;
			c1TopicLink8.Tag = "New";
			c1TopicLink8.Text = "新建...";
			c1TopicLink9.ImageIndex = 2;
			c1TopicLink9.Tag = "Open";
			c1TopicLink9.Text = "更多...";
			c1TopicPage3.Links.Add(c1TopicLink8);
			c1TopicPage3.Links.Add(c1TopicLink9);
			c1TopicPage3.Text = "项目";
			this.oO00_.O.().Pages.Add(c1TopicPage);
			this.oO00_.O.().Pages.Add(c1TopicPage2);
			this.oO00_.O.().Pages.Add(c1TopicPage3);
			this.oO00_.O.().Size = new Size(309, 434);
			this.oO00_.O.().TabIndex = 0;
			this.oO00_.O.().SetTheme(this.oO00_.O.(), "(default)");
			this.oO00_.O.().VisualStyle = C1.Win.C1Command.VisualStyle.Office2010Blue;
			this.oO00_.O.().VisualStyleBase = C1.Win.C1Command.VisualStyle.Office2010Blue;
			this.oOo_Oo.0Oooo.().Owner = this;
			this.o0_O._oO00_0O.().Enabled = true;
			this.o0_O._oO00_0O.().Interval = 60000;
			this.O00._O.().Enabled = true;
			this.O00._O.().Interval = 200;
			this.oO00_.O.().BackColor = Color.FromArgb(240, 240, 240);
			this.oO00_.O.().BorderStyle = BorderStyle.FixedSingle;
			this.oO00_.O.().CanMoveTabs = true;
			this.oO00_.O.().Dock = DockStyle.Fill;
			this.oO00_.O.().Font = new Font("宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.oO00_.O.().HotTrack = true;
			this.oO00_.O.().Location = new Point(0, 154);
			this.oO00_.O.().Margin = new Padding(3, 2, 3, 2);
			this.oO00_.O.().Name = "MainPages";
			this.oO00_.O.().SelectedTabBold = true;
			this.oO00_.O.().ShowTabList = true;
			this.oO00_.O.().ShowToolTips = true;
			this.oO00_.O.().Size = new Size(620, 459);
			this.oO00_.O.().TabIndex = 0;
			this.oO00_.O.().TabsCanFocus = false;
			this.oO00_.O.().TabSizeMode = TabSizeModeEnum.Fit;
			this.oO00_.O.().TabsShowFocusCues = false;
			this.oO00_.O.().TabsSpacing = 2;
			this.oO00_.O.().TabStyle = TabStyleEnum.Office2007;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(SystemInformation.WorkingArea.Width, SystemInformation.WorkingArea.Height);
			base.Controls.Add(this.oO00_.O.());
			base.Controls.Add(this.OOOO_O00.__0.());
			base.Controls.Add(this.oO00_.O.());
			base.Controls.Add(this.oOo_Oo.0Oooo.());
			this.Font = new Font("宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
			base.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.Margin = new Padding(3, 2, 3, 2);
			base.Name = "frmMain";
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "frmMain";
			base.VisualStyleHolder = C1.Win.C1Ribbon.VisualStyle.Office2010Blue;
			base.WindowState = FormWindowState.Maximized;
			((ISupportInitialize)this.oOo_Oo.0Oooo.()).EndInit();
			((ISupportInitialize)this.oO00_.O.()).EndInit();
			((ISupportInitialize)this.OOOO_O00.__0.()).EndInit();
			this.OOOO_O00.__0.().ResumeLayout(false);
			((ISupportInitialize)this.OOOO_O00.__0.()).EndInit();
			this.OOOO_O00.__0.().ResumeLayout(false);
			this.oOo_Oo.0Oooo.().ResumeLayout(false);
			((ISupportInitialize)this.oO00_.O.()).EndInit();
			((ISupportInitialize)this.oOo_Oo.0Oooo.()).EndInit();
			((ISupportInitialize)this.oO00_.O.()).EndInit();
			((ISupportInitialize)this.oO00_.O.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003737 RID: 14135 RVA: 0x001844EC File Offset: 0x001826EC
		private void <<EMPTY_NAME>>(C1ThemeController A_0, ObjectThemeEventArgs A_1)
		{
			if (A_1.Object is C1FlexGrid)
			{
				C1FlexGrid c1FlexGrid = (C1FlexGrid)A_1.Object;
				if (Operators.CompareString(A_1.ThemeName, "", true) > 0 && A_1.ThemeName.StartsWith("Foxtable", StringComparison.OrdinalIgnoreCase))
				{
					c1FlexGrid.Styles.Highlight.BackColor = Color.FromArgb(0, 120, 215);
					c1FlexGrid.Styles.Highlight.ForeColor = Color.White;
				}
				else if (Operators.CompareString(A_1.ThemeName, "", true) > 0 && A_1.ThemeName.StartsWith("Office2013", StringComparison.OrdinalIgnoreCase))
				{
					c1FlexGrid.Styles.Focus.Clear(StyleElementFlags.BackColor);
					c1FlexGrid.Styles.Focus.Clear(StyleElementFlags.ForeColor);
				}
				else if (Operators.CompareString(A_1.ThemeName, "", true) > 0 && A_1.ThemeName.StartsWith("Office2016", StringComparison.OrdinalIgnoreCase))
				{
					c1FlexGrid.Styles.Alternate.Clear(StyleElementFlags.Font);
				}
				if (!(A_1.Object is oO0__0Oo0))
				{
					c1FlexGrid.Styles.Alternate.Clear();
				}
			}
			if (A_1.Object is C1DockingTab && Operators.CompareString(A_1.ThemeName, "System", true) == 0)
			{
				((C1DockingTab)A_1.Object).BorderStyle = BorderStyle.Fixed3D;
			}
		}

		// Token: 0x06003738 RID: 14136 RVA: 0x00184646 File Offset: 0x00182846
		private void <<EMPTY_NAME>>(C1ThemeController A_0, ObjectThemeEventArgs A_1)
		{
			if (A_1.Object is C1Button && Operators.CompareString(A_1.ThemeName, "Foxtable经典蓝", true) == 0)
			{
				((C1Button)A_1.Object).VisualStyle = C1.Win.C1Input.VisualStyle.System;
			}
		}

		// Token: 0x06003739 RID: 14137 RVA: 0x00184679 File Offset: 0x00182879
		[CompilerGenerated]
		internal virtual C1Ribbon <<EMPTY_NAME>>()
		{
			return this.O0_0O0o00000._.;
		}

		// Token: 0x0600373A RID: 14138 RVA: 0x00184684 File Offset: 0x00182884
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Ribbon A_0)
		{
			RibbonEventHandler value = new RibbonEventHandler(this.O.O_____00.);
			C1Ribbon o0_0O0o00000._. = this.O0_0O0o00000._.;
			if (o0_0O0o00000._. != null)
			{
				o0_0O0o00000._..RibbonEvent -= value;
			}
			this.O0_0O0o00000._. = A_0;
			o0_0O0o00000._. = this.O0_0O0o00000._.;
			if (o0_0O0o00000._. != null)
			{
				o0_0O0o00000._..RibbonEvent += value;
			}
		}

		// Token: 0x0600373B RID: 14139 RVA: 0x001846C7 File Offset: 0x001828C7
		[CompilerGenerated]
		internal virtual RibbonApplicationMenu <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x0600373C RID: 14140 RVA: 0x001846CF File Offset: 0x001828CF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonApplicationMenu A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x0600373D RID: 14141 RVA: 0x001846D8 File Offset: 0x001828D8
		[CompilerGenerated]
		internal virtual RibbonConfigToolBar <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x0600373E RID: 14142 RVA: 0x001846E0 File Offset: 0x001828E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonConfigToolBar A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x0600373F RID: 14143 RVA: 0x001846E9 File Offset: 0x001828E9
		[CompilerGenerated]
		internal virtual RibbonGroup <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x06003740 RID: 14144 RVA: 0x001846F1 File Offset: 0x001828F1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonGroup A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x06003741 RID: 14145 RVA: 0x001846FA File Offset: 0x001828FA
		[CompilerGenerated]
		public virtual C1StatusBar <<EMPTY_NAME>>()
		{
			return this.OooOo0_._O.;
		}

		// Token: 0x06003742 RID: 14146 RVA: 0x00184702 File Offset: 0x00182902
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1StatusBar A_0)
		{
			this.OooOo0_._O. = A_0;
		}

		// Token: 0x06003743 RID: 14147 RVA: 0x0018470B File Offset: 0x0018290B
		[CompilerGenerated]
		internal virtual O_O_o_o_O_o <<EMPTY_NAME>>()
		{
			return this.OooOo0_._O.;
		}

		// Token: 0x06003744 RID: 14148 RVA: 0x00184714 File Offset: 0x00182914
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_O_o_o_O_o A_0)
		{
			ControlEventHandler value = new ControlEventHandler(this.O.0o_Oo0__.);
			EventHandler value2 = new EventHandler(this.OOooo0o.Oooo_.);
			SelectedIndexChangingEventHandler value3 = new SelectedIndexChangingEventHandler(this.O.0o_Oo0__.);
			TabPageCancelEventHandler value4 = new TabPageCancelEventHandler(this.O.0o_Oo0__.);
			O_O_o_o_O_o oooOo0_._O. = this.OooOo0_._O.;
			if (oooOo0_._O. != null)
			{
				oooOo0_._O..ControlRemoved -= value;
				oooOo0_._O..SelectedIndexChanged -= value2;
				oooOo0_._O..SelectedIndexChanging -= value3;
				oooOo0_._O..TabPageClosing -= value4;
			}
			this.OooOo0_._O. = A_0;
			oooOo0_._O. = this.OooOo0_._O.;
			if (oooOo0_._O. != null)
			{
				oooOo0_._O..ControlRemoved += value;
				oooOo0_._O..SelectedIndexChanged += value2;
				oooOo0_._O..SelectedIndexChanging += value3;
				oooOo0_._O..TabPageClosing += value4;
			}
		}

		// Token: 0x06003745 RID: 14149 RVA: 0x001847B4 File Offset: 0x001829B4
		[CompilerGenerated]
		internal virtual C1CommandDock <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x06003746 RID: 14150 RVA: 0x001847BC File Offset: 0x001829BC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CommandDock A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x06003747 RID: 14151 RVA: 0x001847C5 File Offset: 0x001829C5
		[CompilerGenerated]
		internal virtual o_o___O___oO <<EMPTY_NAME>>()
		{
			return this.o_0o_0.o0O__O0.;
		}

		// Token: 0x06003748 RID: 14152 RVA: 0x001847D0 File Offset: 0x001829D0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(o_o___O___oO A_0)
		{
			TabPageEventHandler value = new TabPageEventHandler(this.O.O_____00.);
			TabPageCancelEventHandler value2 = new TabPageCancelEventHandler(this.o.OOo_Oo0O00o.);
			o_o___O___oO o_o___O___oO = this.o_0o_0.o0O__O0.;
			if (o_o___O___oO != null)
			{
				o_o___O___oO.TabPageClosed -= value;
				o_o___O___oO.TabPageClosing -= value2;
			}
			this.o_0o_0.o0O__O0. = A_0;
			o_o___O___oO = this.o_0o_0.o0O__O0.;
			if (o_o___O___oO != null)
			{
				o_o___O___oO.TabPageClosed += value;
				o_o___O___oO.TabPageClosing += value2;
			}
		}

		// Token: 0x06003749 RID: 14153 RVA: 0x0018482E File Offset: 0x00182A2E
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O0_0O0o00000._.;
		}

		// Token: 0x0600374A RID: 14154 RVA: 0x00184836 File Offset: 0x00182A36
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O0_0O0o00000._. = A_0;
		}

		// Token: 0x0600374B RID: 14155 RVA: 0x0018483F File Offset: 0x00182A3F
		[CompilerGenerated]
		internal virtual Ooo0 <<EMPTY_NAME>>()
		{
			return this.OooOo0_._O.;
		}

		// Token: 0x0600374C RID: 14156 RVA: 0x00184848 File Offset: 0x00182A48
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Ooo0 A_0)
		{
			C1TopicBarClickEventHandler value = new C1TopicBarClickEventHandler(this.O.O_____00.);
			Ooo0 oooOo0_._O. = this.OooOo0_._O.;
			if (oooOo0_._O. != null)
			{
				oooOo0_._O..LinkClick -= value;
			}
			this.OooOo0_._O. = A_0;
			oooOo0_._O. = this.OooOo0_._O.;
			if (oooOo0_._O. != null)
			{
				oooOo0_._O..LinkClick += value;
			}
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x0018488B File Offset: 0x00182A8B
		[CompilerGenerated]
		internal virtual C1CommandHolder <<EMPTY_NAME>>()
		{
			return this.O0_0O0o00000._.;
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x00184893 File Offset: 0x00182A93
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CommandHolder A_0)
		{
			this.O0_0O0o00000._. = A_0;
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x0018489C File Offset: 0x00182A9C
		[CompilerGenerated]
		internal virtual ToolTip <<EMPTY_NAME>>()
		{
			return this.o_0o_0.o0O__O0.;
		}

		// Token: 0x06003750 RID: 14160 RVA: 0x001848A4 File Offset: 0x00182AA4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolTip A_0)
		{
			this.o_0o_0.o0O__O0. = A_0;
		}

		// Token: 0x06003751 RID: 14161 RVA: 0x001848AD File Offset: 0x00182AAD
		[CompilerGenerated]
		internal virtual System.Windows.Forms.Timer <<EMPTY_NAME>>()
		{
			return this.o_0o_0.o0O__O0.;
		}

		// Token: 0x06003752 RID: 14162 RVA: 0x001848B8 File Offset: 0x00182AB8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.Timer A_0)
		{
			EventHandler value = new EventHandler(this.oO__o0o.O0.);
			System.Windows.Forms.Timer timer = this.o_0o_0.o0O__O0.;
			if (timer != null)
			{
				timer.Tick -= value;
			}
			this.o_0o_0.o0O__O0. = A_0;
			timer = this.o_0o_0.o0O__O0.;
			if (timer != null)
			{
				timer.Tick += value;
			}
		}

		// Token: 0x06003753 RID: 14163 RVA: 0x001848FB File Offset: 0x00182AFB
		[CompilerGenerated]
		internal virtual RibbonBottomToolBar <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x06003754 RID: 14164 RVA: 0x00184903 File Offset: 0x00182B03
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonBottomToolBar A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x06003755 RID: 14165 RVA: 0x0018490C File Offset: 0x00182B0C
		[CompilerGenerated]
		internal virtual RibbonTopToolBar <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x06003756 RID: 14166 RVA: 0x00184914 File Offset: 0x00182B14
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonTopToolBar A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x06003757 RID: 14167 RVA: 0x0018491D File Offset: 0x00182B1D
		[CompilerGenerated]
		internal virtual System.Windows.Forms.Timer <<EMPTY_NAME>>()
		{
			return this.O0O__.00_00_.;
		}

		// Token: 0x06003758 RID: 14168 RVA: 0x00184928 File Offset: 0x00182B28
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.Timer A_0)
		{
			EventHandler value = new EventHandler(this.O_00_ooO_o_.O.);
			System.Windows.Forms.Timer o0O__.00_00_. = this.O0O__.00_00_.;
			if (o0O__.00_00_. != null)
			{
				o0O__.00_00_..Tick -= value;
			}
			this.O0O__.00_00_. = A_0;
			o0O__.00_00_. = this.O0O__.00_00_.;
			if (o0O__.00_00_. != null)
			{
				o0O__.00_00_..Tick += value;
			}
		}

		// Token: 0x06003759 RID: 14169 RVA: 0x0018496B File Offset: 0x00182B6B
		[CompilerGenerated]
		private virtual RibbonQat <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x0600375A RID: 14170 RVA: 0x00184973 File Offset: 0x00182B73
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(RibbonQat A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x0600375B RID: 14171 RVA: 0x0018497C File Offset: 0x00182B7C
		[CompilerGenerated]
		private virtual RibbonTab <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x0600375C RID: 14172 RVA: 0x00184984 File Offset: 0x00182B84
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(RibbonTab A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x0600375D RID: 14173 RVA: 0x0018498D File Offset: 0x00182B8D
		[CompilerGenerated]
		private virtual ImageList <<EMPTY_NAME>>()
		{
			return this.o_0o_0.o0O__O0.;
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x00184995 File Offset: 0x00182B95
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(ImageList A_0)
		{
			this.o_0o_0.o0O__O0. = A_0;
		}

		// Token: 0x0600375F RID: 14175 RVA: 0x0018499E File Offset: 0x00182B9E
		[CompilerGenerated]
		private virtual C1ThemeController <<EMPTY_NAME>>()
		{
			return this.OooOo0_._O.;
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x001849A8 File Offset: 0x00182BA8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(C1ThemeController A_0)
		{
			ObjectThemeEventHandler value = new ObjectThemeEventHandler(this.o.OOo_Oo0O00o.);
			ObjectThemeEventHandler value2 = new ObjectThemeEventHandler(this.O.O_____00.);
			C1ThemeController oooOo0_._O. = this.OooOo0_._O.;
			if (oooOo0_._O. != null)
			{
				oooOo0_._O..ObjectThemeApplied -= value;
				oooOo0_._O..ObjectThemeApplying -= value2;
			}
			this.OooOo0_._O. = A_0;
			oooOo0_._O. = this.OooOo0_._O.;
			if (oooOo0_._O. != null)
			{
				oooOo0_._O..ObjectThemeApplied += value;
				oooOo0_._O..ObjectThemeApplying += value2;
			}
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x00184A06 File Offset: 0x00182C06
		[CompilerGenerated]
		internal virtual RibbonLabel <<EMPTY_NAME>>()
		{
			return this.OooOo0_._O.;
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x00184A0E File Offset: 0x00182C0E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonLabel A_0)
		{
			this.OooOo0_._O. = A_0;
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x00184A17 File Offset: 0x00182C17
		[CompilerGenerated]
		internal virtual RibbonProgressBar <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x06003764 RID: 14180 RVA: 0x00184A1F File Offset: 0x00182C1F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonProgressBar A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x06003765 RID: 14181 RVA: 0x00184A28 File Offset: 0x00182C28
		[CompilerGenerated]
		internal virtual RibbonLabel <<EMPTY_NAME>>()
		{
			return this.O.o_O_oo__0.;
		}

		// Token: 0x06003766 RID: 14182 RVA: 0x00184A30 File Offset: 0x00182C30
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonLabel A_0)
		{
			this.O.o_O_oo__0. = A_0;
		}

		// Token: 0x06003767 RID: 14183 RVA: 0x00184A39 File Offset: 0x00182C39
		[CompilerGenerated]
		internal virtual RibbonLabel <<EMPTY_NAME>>()
		{
			return this.O__o.O0.;
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x00184A41 File Offset: 0x00182C41
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonLabel A_0)
		{
			this.O__o.O0. = A_0;
		}

		// Token: 0x06003769 RID: 14185 RVA: 0x00184A4A File Offset: 0x00182C4A
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O0_0O0o00000._.;
		}

		// Token: 0x0600376A RID: 14186 RVA: 0x00184A54 File Offset: 0x00182C54
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			TabPageEventHandler value = new TabPageEventHandler(this.O.O_____00.);
			TabPageCancelEventHandler value2 = new TabPageCancelEventHandler(this.o.OOo_Oo0O00o.);
			C1DockingTab o0_0O0o00000._. = this.O0_0O0o00000._.;
			if (o0_0O0o00000._. != null)
			{
				o0_0O0o00000._..TabPageClosed -= value;
				o0_0O0o00000._..TabPageClosing -= value2;
			}
			this.O0_0O0o00000._. = A_0;
			o0_0O0o00000._. = this.O0_0O0o00000._.;
			if (o0_0O0o00000._. != null)
			{
				o0_0O0o00000._..TabPageClosed += value;
				o0_0O0o00000._..TabPageClosing += value2;
			}
		}

		// Token: 0x0600376B RID: 14187 RVA: 0x00184AB2 File Offset: 0x00182CB2
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O.o_O_oo__0.;
		}

		// Token: 0x0600376C RID: 14188 RVA: 0x00184ABC File Offset: 0x00182CBC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			TabPageEventHandler value = new TabPageEventHandler(this.O.O_____00.);
			TabPageCancelEventHandler value2 = new TabPageCancelEventHandler(this.o.OOo_Oo0O00o.);
			C1DockingTab o.o_O_oo__0. = this.O.o_O_oo__0.;
			if (o.o_O_oo__0. != null)
			{
				o.o_O_oo__0..TabPageClosed -= value;
				o.o_O_oo__0..TabPageClosing -= value2;
			}
			this.O.o_O_oo__0. = A_0;
			o.o_O_oo__0. = this.O.o_O_oo__0.;
			if (o.o_O_oo__0. != null)
			{
				o.o_O_oo__0..TabPageClosed += value;
				o.o_O_oo__0..TabPageClosing += value2;
			}
		}

		// Token: 0x0600376D RID: 14189 RVA: 0x00184B1A File Offset: 0x00182D1A
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.oO__O.OO0.;
		}

		// Token: 0x0600376E RID: 14190 RVA: 0x00184B24 File Offset: 0x00182D24
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			TabPageEventHandler value = new TabPageEventHandler(this.O.O_____00.);
			TabPageCancelEventHandler value2 = new TabPageCancelEventHandler(this.o.OOo_Oo0O00o.);
			C1DockingTab c1DockingTab = this.oO__O.OO0.;
			if (c1DockingTab != null)
			{
				c1DockingTab.TabPageClosed -= value;
				c1DockingTab.TabPageClosing -= value2;
			}
			this.oO__O.OO0. = A_0;
			c1DockingTab = this.oO__O.OO0.;
			if (c1DockingTab != null)
			{
				c1DockingTab.TabPageClosed += value;
				c1DockingTab.TabPageClosing += value2;
			}
		}

		// Token: 0x0600376F RID: 14191 RVA: 0x00184B82 File Offset: 0x00182D82
		[CompilerGenerated]
		internal virtual FileSystemWatcher <<EMPTY_NAME>>()
		{
			return this.O0_0O0o00000._.;
		}

		// Token: 0x06003770 RID: 14192 RVA: 0x00184B8C File Offset: 0x00182D8C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(FileSystemWatcher A_0)
		{
			FileSystemEventHandler value = new FileSystemEventHandler(this.o00_0O_OO.oOoO.);
			FileSystemWatcher o0_0O0o00000._. = this.O0_0O0o00000._.;
			if (o0_0O0o00000._. != null)
			{
				o0_0O0o00000._..Created -= value;
			}
			this.O0_0O0o00000._. = A_0;
			o0_0O0o00000._. = this.O0_0O0o00000._.;
			if (o0_0O0o00000._. != null)
			{
				o0_0O0o00000._..Created += value;
			}
		}

		// Token: 0x06003771 RID: 14193 RVA: 0x00184BD0 File Offset: 0x00182DD0
		internal void <<EMPTY_NAME>>()
		{
			int num2;
			int num5;
			object obj2;
			try
			{
				IL_00:
				int num = 1;
				if (this.oOo_Oo.0Oooo.() == null)
				{
					goto IL_2E;
				}
				IL_0A:
				num = 2;
				this.oOo_Oo.0Oooo.().EnableRaisingEvents = false;
				IL_18:
				num = 3;
				this.oOo_Oo.0Oooo.().Dispose();
				IL_25:
				num = 4;
				this.O.0o_Oo0__.(null);
				IL_2E:
				num = 5;
				this.OOOo_O.o_.(O00O0_oo_.O__o00o0.Ooo..ControlTheme);
				IL_40:
				num = 6;
				this.o0O._0OoOoOo.(O00O0_oo_.O__o00o0.Ooo..RibbonTheme);
				IL_52:
				num = 7;
				if (Operators.CompareString(this.oOo_Oo.0Oooo.().Font.Name, O00O0_oo_.O__o00o0.Ooo..GetRibbonFontName, true) == 0 && this.oOo_Oo.0Oooo.().Font.Size == (float)O00O0_oo_.O__o00o0.Ooo..GetRibbonFontSize)
				{
					goto IL_CA;
				}
				IL_93:
				num = 8;
				this.oOo_Oo.0Oooo.().Font = new Font(O00O0_oo_.O__o00o0.Ooo..GetRibbonFontName, (float)O00O0_oo_.O__o00o0.Ooo..GetRibbonFontSize, this.oOo_Oo.0Oooo.().Font.Style);
				IL_CA:
				num = 9;
				this.o_0o_0.o0O__O0. = null;
				IL_D4:
				num = 10;
				if (!base.Visible)
				{
					goto IL_EE;
				}
				IL_DF:
				num = 11;
				ShareLibriay.LockWindowUpdate(base.Handle);
				IL_EE:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_F5:
				num = 13;
				this.oO00_.O.().Visible = false;
				IL_104:
				num = 14;
				if (this.OOo0.o..O._ooo0__.() == null)
				{
					goto IL_158;
				}
				IL_114:
				num = 15;
				IEnumerator<Foxtable.Table> enumerator = this.OOo0.o..O._ooo0__.().GetEnumerator();
				while (enumerator.MoveNext())
				{
					Foxtable.Table a_ = enumerator.Current;
					IL_134:
					num = 16;
					O__OO0__O.Oo_.o_00oo.(a_);
					IL_13E:
					num = 17;
				}
				IL_14A:
				num = 18;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_158:
				num = 19;
				this.o0O._o__O000o. = true;
				IL_162:
				num = 20;
				if (this.oO00_.O.().TabPages.Count <= 0)
				{
					goto IL_4B1;
				}
				IL_17B:
				num = 21;
				for (int i = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1; i >= 0; i += -1)
				{
					IL_19B:
					num = 22;
					C1DockingTabPage c1DockingTabPage = Main.O0.oOO00..oO00_.O.().TabPages[i];
					IL_1B6:
					num = 23;
					ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)c1DockingTabPage;
					IL_1C2:
					num = 24;
					Foxtable.Table table = ooOOoOoOo_O.O.o0ooo_0_oo_.();
					IL_1CE:
					num = 25;
					ooOOoOoOo_O.O.o0ooo_0_oo_.(null);
					IL_1D9:
					num = 26;
					ooOOoOoOo_O.OO.Oo0ooO_.(null);
					IL_1E4:
					num = 27;
					O_O_o_o_O_o o_O_o_o_O_o = (O_O_o_o_O_o)ooOOoOoOo_O.Controls[0];
					IL_1FB:
					num = 28;
					IEnumerator enumerator2 = o_O_o_o_O_o.TabPages[0].Controls.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						object obj = enumerator2.Current;
						System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
						IL_22A:
						num = 29;
						if (control is O0_0_oO0)
						{
							IL_239:
							num = 30;
							for (int j = control.Controls.Count - 1; j >= 0; j += -1)
							{
								IL_251:
								num = 31;
								System.Windows.Forms.Control control2 = control.Controls[j];
								IL_264:
								num = 32;
								if (control2 is O_O_o_o_O_o)
								{
									IL_273:
									num = 33;
									O_O_o_o_O_o o_O_o_o_O_o2 = (O_O_o_o_O_o)control2;
									IL_27F:
									num = 34;
									for (int k = o_O_o_o_O_o2.TabPages.Count - 1; k >= 0; k += -1)
									{
										IL_297:
										num = 35;
										C1DockingTabPage c1DockingTabPage2 = o_O_o_o_O_o2.TabPages[k];
										IL_2AA:
										num = 36;
										if (c1DockingTabPage2.Controls.Count > 0 && c1DockingTabPage2.Controls[0] is oO0__0Oo0)
										{
											IL_2D3:
											num = 37;
											oO0__0Oo0 oO0__0Oo = (oO0__0Oo0)c1DockingTabPage2.Controls[0];
											IL_2EA:
											num = 38;
											OOOoO__0_o0 ooooO__0_o = oO0__0Oo.o.OoO00OOo0O0o..View;
											IL_2FB:
											num = 39;
											oO0__0Oo.o.OoO00OOo0O0o..foxGrid = null;
											IL_30B:
											num = 40;
											oO0__0Oo.o.OoO00OOo0O0o. = null;
											IL_316:
											num = 41;
											oO0__0Oo.SetDataBinding(null, null);
											IL_322:
											num = 42;
											ooooO__0_o.Dispose();
											IL_32C:
											num = 43;
											oO0__0Oo.O0_o_0__o.0O.();
											IL_336:
											num = 44;
											oO0__0Oo.Controls.Clear();
											IL_345:
											num = 45;
											oO0__0Oo.Dispose();
										}
										IL_34F:
										num = 46;
										c1DockingTabPage2.Controls.Clear();
										IL_35E:
										num = 47;
										((O_O_o_o_O_o)control2).TabPages.RemoveAt(k);
										IL_374:
										num = 48;
										c1DockingTabPage2.Dispose();
										IL_37E:
										num = 49;
									}
									IL_38F:
									num = 50;
									o_O_o_o_O_o2.TabPages.Clear();
									IL_39E:
									num = 51;
									o_O_o_o_O_o2.Dispose();
									IL_3A8:
									o_O_o_o_O_o2 = null;
								}
								IL_3AB:
								num = 53;
							}
							IL_3BC:
							num = 54;
							O0_0_oO0 o0_0_oO = (O0_0_oO0)control;
							IL_3C8:
							num = 55;
							o0_0_oO.oo_O0O.0_o_0__.(null);
							IL_3D3:
							o0_0_oO = null;
						}
						IL_3D6:
						num = 57;
					}
					IL_3E5:
					num = 58;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
					IL_3FD:
					num = 59;
					ooOOoOoOo_O.Controls.Clear();
					IL_40C:
					num = 60;
					if (table != null)
					{
						IL_413:
						num = 61;
						oO0__0Oo0 oO0__0Oo2 = table.foxGrid;
						IL_41F:
						num = 62;
						OOOoO__0_o0 ooooO__0_o2 = table.View;
						IL_42B:
						num = 63;
						table.foxGrid = null;
						IL_436:
						num = 64;
						oO0__0Oo2.o.OoO00OOo0O0o. = null;
						IL_441:
						num = 65;
						oO0__0Oo2.SetDataBinding(null, null);
						IL_44D:
						num = 66;
						ooooO__0_o2.Dispose();
						IL_457:
						num = 67;
						oO0__0Oo2.O0_o_0__o.0O.();
						IL_461:
						num = 68;
						oO0__0Oo2.Controls.Clear();
						IL_470:
						num = 69;
						oO0__0Oo2.Dispose();
					}
					IL_47A:
					ooOOoOoOo_O = null;
					IL_47D:
					num = 71;
					Main.O0.oOO00..oO00_.O.().TabPages.RemoveAt(i);
					IL_496:
					num = 72;
					c1DockingTabPage.Dispose();
					IL_4A0:
					num = 73;
				}
				IL_4B1:
				num = 74;
				this.o0O._o__O000o. = false;
				IL_4BB:
				num = 75;
				this.OOo0.o..oo0.ooOo_OO0O.();
				IL_4C9:
				num = 76;
				this.oO00_.O.().TabPages.Clear();
				IL_4DC:
				num = 77;
				OO_00oOO.O0O.__00oO00. = null;
				IL_4E5:
				num = 78;
				OO_00oOO.o.0oo__. = null;
				IL_4EE:
				num = 79;
				O00O0_oo_.OoO.oO0OO. = true;
				IL_4F7:
				num = 80;
				O00O0_oo_.O__o00o0.Ooo..ApplicationName = o_0_oOO__.oO._0o_O0oOo.("DataView");
				IL_50E:
				num = 81;
				IEnumerator<Foxtable.Table> enumerator3 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					Foxtable.Table table2 = enumerator3.Current;
					IL_52B:
					num = 82;
					if (!table2.IsRelation)
					{
						IL_53A:
						num = 84;
						if (!table2.Name.StartsWith("_") && Operators.CompareString(OooOOo.O_o0._0_00., "", true) > 0)
						{
							IL_563:
							num = 85;
							Main.ProcessForm.O0O.O_O000o0O.(OooOOo.O_o0._0_00..Replace("{0}", table2.Name));
						}
						IL_586:
						num = 86;
						Application.DoEvents();
						IL_58E:
						num = 87;
						IEnumerator<Foxtable.Table> enumerator4 = OO_00oOO.Tables.GetEnumerator();
						while (enumerator4.MoveNext())
						{
							Foxtable.Table table3 = enumerator4.Current;
							IL_5AB:
							num = 88;
							if (table3.IsRelation)
							{
								IL_5BA:
								num = 90;
								if (table3.Name.StartsWith(table2.Name + "."))
								{
									IL_5DC:
									num = 91;
									table3.foxGrid.Visible = false;
									IL_5EC:
									num = 92;
									base.Controls.Add(table3.foxGrid);
									IL_601:
									num = 93;
									table3.o.____O_.(true);
									IL_60D:
									num = 94;
									base.Controls.Remove(table3.foxGrid);
									IL_622:
									num = 95;
									table3.foxGrid.Visible = true;
									IL_632:
									num = 96;
									table3.foxGrid.Cols.DefaultSize = 98;
								}
							}
							IL_648:
							num = 97;
						}
						IL_657:
						num = 98;
						if (enumerator4 != null)
						{
							enumerator4.Dispose();
						}
						IL_665:
						num = 99;
						ooOOoOoOo_O value = new ooOOoOoOo_O(table2);
						IL_671:
						num = 100;
						this.oO00_.O.().TabPages.Add(value);
						IL_687:
						num = 101;
						table2.o0000o0.00_.(true);
						IL_692:
						num = 102;
						table2.o.____O_.(true);
						IL_69E:
						num = 103;
						table2.foxGrid.O._00_0_. = table2.foxGrid.BottomRow;
						IL_6B9:
						num = 104;
						table2.foxGrid.Cols.DefaultSize = 98;
					}
					IL_6CF:
					num = 105;
				}
				IL_6DE:
				num = 106;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
				IL_6EC:
				num = 107;
				IEnumerator<Foxtable.Table> enumerator5 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					Foxtable.Table table4 = enumerator5.Current;
					IL_709:
					num = 108;
					if (table4.IsRelation)
					{
						IL_715:
						num = 109;
						if (table4.foxGrid.FindForm() == null)
						{
							IL_729:
							num = 111;
							if (table4._frdAutoOpen)
							{
								IL_735:
								num = 112;
								table4.Visible = true;
							}
							IL_740:
							num = 113;
							table4.foxGrid.O._00_0_. = table4.foxGrid.BottomRow;
						}
					}
					else
					{
						IL_760:
						num = 115;
						if (table4.TableType == TableTypeEnum.Normal && !table4.View.O_O_OoO.0O.())
						{
							IL_780:
							num = 116;
							IEnumerator<Col> enumerator6 = table4.Cols.GetEnumerator();
							while (enumerator6.MoveNext())
							{
								Col col = enumerator6.Current;
								IL_79C:
								num = 117;
								if (col.DataCol.ExtendType == ExtendTypeEnum.Images || col.DataCol.ExtendType == ExtendTypeEnum.Files || (col.DataCol.IsString && (col.DataCol.MaxLength == -1 || col.DataCol.MaxLength > 2048)))
								{
									IL_7ED:
									num = 118;
									if (col.DataCol.AutoOpen)
									{
										IL_7FE:
										num = 119;
										col.OpenWindow(0);
									}
								}
								IL_809:
								num = 120;
							}
							IL_818:
							num = 121;
							if (enumerator6 != null)
							{
								enumerator6.Dispose();
							}
						}
					}
					IL_826:
					num = 122;
				}
				IL_835:
				num = 123;
				if (enumerator5 != null)
				{
					enumerator5.Dispose();
				}
				IL_843:
				num = 124;
				O00O0_oo_.O__o00o0.Ooo..O0OO_O0_0._o0.();
				IL_850:
				num = 125;
				this.o.0_OO0OO. = this.o0_O._oO00_0O.(false);
				IL_860:
				num = 126;
				if (this.o.0_OO0OO. == 2)
				{
					goto IL_875;
				}
				IL_86C:
				num = 127;
				this.O00O.O.();
				IL_875:
				num = 128;
				IEnumerator<DataTable> enumerator7 = OO_00oOO.DataTables.GetEnumerator();
				while (enumerator7.MoveNext())
				{
					DataTable dataTable = enumerator7.Current;
					IL_892:
					num = 129;
					dataTable.Oo_o.o0.();
					IL_89F:
					num = 130;
				}
				IL_8AE:
				num = 131;
				if (enumerator7 != null)
				{
					enumerator7.Dispose();
				}
				IL_8BF:
				num = 132;
				if (this.oO00_.O.().TabPages.Count != 0)
				{
					goto IL_997;
				}
				IL_8DA:
				num = 133;
				string text = "一二三四五六七八九十";
				IL_8E7:
				num = 134;
				DataTableBuilder dataTableBuilder = new DataTableBuilder("表1");
				IL_8F9:
				num = 135;
				int num3 = 1;
				do
				{
					IL_902:
					num = 136;
					dataTableBuilder.AddDef("第" + Conversions.ToString(text[num3 - 1]) + "列", typeof(string), 32);
					IL_93A:
					num = 137;
					num3++;
				}
				while (num3 <= 10);
				IL_94C:
				num = 138;
				dataTableBuilder.Build(false);
				IL_95B:
				num = 139;
				OO_00oOO.Tables["表1"].AddNew(10);
				IL_978:
				num = 140;
				OO_00oOO.DataTables["表1"].BaseTable.AcceptChanges();
				IL_997:
				num = 141;
				this.oO00_.O.().Visible = true;
				IL_9A9:
				num = 142;
				string a_2 = "LoadUserSetting_" + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_9CA:
				num = 143;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_2, null, true, this.OOo0.o., false);
				IL_9E5:
				num = 144;
				this.oO00_.O.().ShowTabs = O00O0_oo_.O__o00o0.Ooo..ShowTableCaption;
				IL_A00:
				num = 145;
				this.oO00_.O.().CanMoveTabs = O00O0_oo_.O__o00o0.Ooo..AllowMoveTable;
				IL_A1B:
				num = 146;
				this.oO00_.O.().ShowTabList = O00O0_oo_.O__o00o0.Ooo..ShowTableList;
				IL_A36:
				num = 147;
				this.oO00_.O.().CanCloseTabs = O00O0_oo_.O__o00o0.Ooo..ShowCloseButton;
				IL_A51:
				num = 148;
				this.oO00_.O.().CloseBox = O00O0_oo_.O__o00o0.Ooo..CloseButton;
				IL_A6C:
				num = 149;
				Dictionary<string, OOOoO__0_o0>.ValueCollection.Enumerator enumerator8 = O00O0_oo_.o.0_o0.().Values.GetEnumerator();
				while (enumerator8.MoveNext())
				{
					OOOoO__0_o0 ooooO__0_o3 = enumerator8.Current;
					IL_A8E:
					num = 150;
					if (ooooO__0_o3.Oo_OOooO_.oo.() && !ooooO__0_o3.O_.o_oOo_O.().OO__oO.Oo0Oo_.())
					{
						IL_AAB:
						num = 151;
						ooooO__0_o3.set_Filter(ooooO__0_o3.get_Filter());
					}
					IL_ABF:
					num = 152;
				}
				IL_ACE:
				num = 153;
				((IDisposable)enumerator8).Dispose();
				IL_AE1:
				num = 154;
				IEnumerator<Foxtable.Table> enumerator9 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator9.MoveNext())
				{
					Foxtable.Table table5 = enumerator9.Current;
					IL_AFE:
					num = 155;
					if (table5.Grid.FindForm() != null)
					{
						IL_B12:
						num = 156;
						if (table5.Grid.RowSel == table5.Grid.Rows.Fixed)
						{
							IL_B37:
							num = 157;
							table5.Grid.ScrollPosition = new Point(0, 0);
						}
					}
					IL_B50:
					num = 158;
				}
				IL_B5F:
				num = 159;
				if (enumerator9 != null)
				{
					enumerator9.Dispose();
				}
				IL_B70:
				num = 160;
				O00O0_oo_.O__o00o0.Ooo..o0Oo.00_0. = o__Oo__OOO0_.oo00__O0_._oO.(O00O0_oo_.O__o00o0.Ooo..o.oOo000O0.(), "ribbon", "code");
				IL_B99:
				num = 161;
				O00O0_oo_.O__o00o0.Ooo..O_00.oO0. = o__Oo__OOO0_.oo00__O0_._oO.(O00O0_oo_.O__o00o0.Ooo..oo0_.O0_OO0o0O.(), "ribbon", "code");
				IL_BC2:
				num = 162;
				if (!base.Visible)
				{
					goto IL_BE1;
				}
				IL_BD0:
				num = 163;
				ShareLibriay.LockWindowUpdate(IntPtr.Zero);
				IL_BE1:
				num = 164;
				if (this.oO00_.O.().SelectedTab == null)
				{
					goto IL_C29;
				}
				IL_BF4:
				num = 165;
				if (this.oO00_.O.().SelectedTab.Controls.Count <= 0)
				{
					goto IL_C29;
				}
				IL_C12:
				num = 166;
				this.oO00_.O.().SelectedTab.Focus();
				IL_C29:
				num = 167;
				OO_00oOO.Vars["SysUpdatePrintInfo"] = true;
				IL_C44:
				num = 168;
				Main.O0_.O0__000_O.();
				IL_C4F:
				num = 169;
				if (this.OOOO_O00.__0.().TabPages.Count != 0)
				{
					goto IL_C79;
				}
				IL_C67:
				num = 170;
				this.OOOO_O00.__0.().Visible = false;
				IL_C79:
				num = 171;
				this.o.OOO.();
				IL_C85:
				num = 172;
				if (O00O0_oo_.O__o00o0.Ooo..MaxForm)
				{
					goto IL_D67;
				}
				IL_C9A:
				num = 173;
				O0_0_O__.SetForegroundWindow(base.Handle);
				IL_CAC:
				num = 174;
				if (!O00O0_oo_.O__o00o0.Ooo..AllowResize)
				{
					goto IL_CCD;
				}
				IL_CBE:
				num = 175;
				base.FormBorderStyle = FormBorderStyle.Sizable;
				goto IL_CDA;
				IL_CCD:
				num = 177;
				base.FormBorderStyle = FormBorderStyle.FixedDialog;
				IL_CDA:
				num = 178;
				base.WindowState = FormWindowState.Normal;
				IL_CE7:
				num = 179;
				base.Size = new Size(Math.Max(400, O00O0_oo_.O__o00o0.Ooo..FormWidth), Math.Max(400, O00O0_oo_.O__o00o0.Ooo..FormHeight));
				IL_D20:
				num = 180;
				base.WindowState = FormWindowState.Normal;
				IL_D2D:
				num = 181;
				base.MaximizeBox = O00O0_oo_.O__o00o0.Ooo..MaximizeBox;
				IL_D43:
				num = 182;
				base.MinimizeBox = O00O0_oo_.O__o00o0.Ooo..MinimizeBox;
				IL_D59:
				num = 183;
				base.CenterToScreen();
				goto IL_D86;
				IL_D67:
				num = 185;
				O0_0_O__.SetForegroundWindow(base.Handle);
				IL_D79:
				num = 186;
				base.WindowState = FormWindowState.Maximized;
				IL_D86:
				num = 187;
				if (OO_00oOO.User.Type != UserTypeEnum.Developer || !O00O0_oo_.Ooo_Oo.O0ooO.(O00O0_oo_.O__o00o0.Ooo.))
				{
					goto IL_DB1;
				}
				IL_DA4:
				num = 188;
				base.WindowState = FormWindowState.Maximized;
				IL_DB1:
				num = 189;
				this.OOo0.o. = DateTime.Now;
				IL_DC2:
				num = 190;
				this.O.0o_Oo0__.(new FileSystemWatcher());
				IL_DD3:
				num = 191;
				this.oOo_Oo.0Oooo.().Path = OO_00oOO.ProjectPath + "Bin";
				IL_DF3:
				num = 192;
				this.oOo_Oo.0Oooo.().EnableRaisingEvents = true;
				IL_E05:
				goto IL_115B;
				IL_E0A:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_111C:
				goto IL_1150;
				IL_111E:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_112E:;
			}
			catch when (endfilter(obj2 is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_111E;
			}
			IL_1150:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_115B:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x00185D5C File Offset: 0x00183F5C
		internal void <<EMPTY_NAME>>(DataRelation A_0, bool A_1)
		{
			string value = string.Concat(new string[]
			{
				".",
				A_0.ParentTable.TableName,
				".",
				A_0.ChildTable.TableName,
				"."
			});
			string value2 = string.Concat(new string[]
			{
				".",
				A_0.ChildTable.TableName,
				".",
				A_0.ParentTable.TableName,
				"."
			});
			try
			{
				foreach (object obj in this.oO00_.O.().TabPages)
				{
					ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
					try
					{
						foreach (Foxtable.Table table in OO_00oOO.Tables)
						{
							if (table.View.O_.o_oOo_O.() != null)
							{
								string text = "." + table.View.oo0O.oo_O0__O.() + ".";
								if ((text.IndexOf(value) >= 0 || (text.IndexOf(value2) >= 0 && table.foxGrid.FindForm() == null)) && table.View.oo0O.oo_O0__O.().StartsWith(ooOOoOoOo_O.Name + ".") && table.foxGrid.FindForm() == null)
								{
									if (A_1)
									{
										ooOOoOoOo_O.OOoo_O0__.00O.().O_.__.(table, false);
									}
									table.o.____O_.(true);
									table.foxGrid.Cols.DefaultSize = 98;
								}
							}
						}
					}
					finally
					{
						IEnumerator<Foxtable.Table> enumerator2;
						if (enumerator2 != null)
						{
							enumerator2.Dispose();
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x06003773 RID: 14195 RVA: 0x00185F44 File Offset: 0x00184144
		internal void <<EMPTY_NAME>>()
		{
			if (this.oOo_Oo.0Oooo.().SelectedTab == null && this.oOo_Oo.0Oooo.().Tabs.Count > 0)
			{
				int num = this.oOo_Oo.0Oooo.().Tabs.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (this.oOo_Oo.0Oooo.().Tabs[i].Visible && this.oOo_Oo.0Oooo.().Tabs[i].Enabled)
					{
						this.oOo_Oo.0Oooo.().SelectedTabIndex = i;
						return;
					}
				}
			}
		}

		// Token: 0x06003774 RID: 14196 RVA: 0x00185FD0 File Offset: 0x001841D0
		internal void <<EMPTY_NAME>>()
		{
			O_O_o_o_O_o o_O_o_o_O_o = this.oO00_.O.();
			o_O_o_o_O_o.SuspendLayout();
			o_O_o_o_O_o.Alignment = O00O0_oo_.O__o00o0.Ooo..TabPosition;
			o_O_o_o_O_o.AlignTabs = O00O0_oo_.O__o00o0.Ooo..TabAlign;
			o_O_o_o_O_o.MultiLine = O00O0_oo_.O__o00o0.Ooo..MultiLine;
			o_O_o_o_O_o.TextDirection = O00O0_oo_.O__o00o0.Ooo..TextDirection;
			o_O_o_o_O_o.TabLayout = O00O0_oo_.O__o00o0.Ooo..TabLayout;
			o_O_o_o_O_o.TabsSpacing = O00O0_oo_.O__o00o0.Ooo..TabsSpacing;
			o_O_o_o_O_o.ResumeLayout();
		}

		// Token: 0x06003775 RID: 14197 RVA: 0x00186050 File Offset: 0x00184250
		internal int <<EMPTY_NAME>>(bool A_0 = false)
		{
			bool a_ = OO_00oOO.SystemReady;
			int result;
			try
			{
				OO_00oOO.SystemReady = false;
				if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.0oO0oOOo00.()].Rows.Count <= 6 || A_0 || (OO_00oOO.User.Type == UserTypeEnum.Developer && OO_00oOO.ModifierKey == Keys.Control))
				{
					if (this.O0O_oO_.o0Oo0_.)
					{
						if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
						{
							this.Text = "Foxtable - 新项目";
						}
						else
						{
							this.Text = "Foxtable - " + c.oo0o__o00O._.().FileSystem.GetName(OO_00oOO.ProjectFile);
						}
						return 0;
					}
					OO_00oOO.SystemMenu = true;
					this.O0O_oO_.o0Oo0_. = true;
					O00O0_oo_.OO_0.0o. = null;
					if (!c.oo0o__o00O._.().FileSystem.FileExists(O00O0_oo_.o_O0_.O0.()))
					{
						MessageBox.Show("系统菜单文件不存在或者已经被删除，无法生成菜单！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return 0;
					}
					O00O0_oo_.Oo.O_. = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + "\\Images\\";
					OleDbConnection selectConnection = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(O00O0_oo_.o_O0_.O0.()));
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("Select * From [" + o0oO0O0_0__.o0o0o._O0OoO.() + "]", selectConnection);
					this.o.0_OO0OO. = new DataTable();
					oleDbDataAdapter.FillSchema(this.o.0_OO0OO., SchemaType.Source);
					oleDbDataAdapter.Fill(this.o.0_OO0OO.);
					string text = O00O0_oo_.Ooo_Oo.O0ooO.() + "Bin\\Foxtable.Ribbon.dll";
					if (OO_00oOO.FileSys.FileExists(text))
					{
						O00O0_oo_.OO_0.0o. = Assembly.Load(File.ReadAllBytes(text));
					}
					else
					{
						O00O0_oo_.OO_0.0o. = Ooo_.O._00o.(this.o.0_OO0OO., "", "", new string[]
						{
							"Key"
						}, "Ribbon", text, null, null);
					}
				}
				else
				{
					this.O0O_oO_.o0Oo0_. = false;
					OO_00oOO.SystemMenu = false;
					string text2 = OO_00oOO.ProjectPath + "Bin\\" + OooOOo.ooo_O.0.("") + ".Ribbon.dll";
					this.o.0_OO0OO. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.0oO0oOOo00.()];
					if (OO_00oOO.FileSys.FileExists(text2))
					{
						O00O0_oo_.OO_0.0o. = Assembly.Load(File.ReadAllBytes(text2));
					}
					else
					{
						O00O0_oo_.OO_0.0o. = Ooo_.O._00o.(this.o.0_OO0OO., "", "", new string[]
						{
							"Key"
						}, "Ribbon", text2, O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], null);
					}
				}
				ooo00_OoO_O_ ooo00_OoO_O_ = new ooo00_OoO_O_();
				Ribbon ribbon = new Ribbon(this.o.0_OO0OO.);
				ooo00_OoO_O_.oo000Oo.o_.(this.oOo_Oo.0Oooo.(), O00O0_oo_.Ooo_Oo.O0ooO.(), this.oOo_Oo.0Oooo.(), ribbon);
				this.oOo_Oo.0Oooo.().HideTabHeaderRow = !this.oOo_Oo.0Oooo.().HideTabHeaderRow;
				this.oOo_Oo.0Oooo.().HideTabHeaderRow = !this.oOo_Oo.0Oooo.().HideTabHeaderRow;
				O00O0_oo_.Oo.O_. = true;
				string a_2 = "Load_" + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_2, new object[0], true, this.OOo0.o., false);
				result = Conversions.ToInteger(Interaction.IIf(ribbon.Minimized, 2, 1));
			}
			catch (Exception a_3)
			{
				O0_0_O__.o0OOo__._o.(a_3, "");
			}
			finally
			{
				OO_00oOO.SystemReady = a_;
				O00O0_oo_.Oo.O_. = c.oo0o__o00O._.().FileSystem.GetParentPath(OO_00oOO.ProjectFile) + "\\Images\\";
			}
			return result;
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x00186400 File Offset: 0x00184600
		internal ooOOoOoOo_O <<EMPTY_NAME>>(string A_0)
		{
			try
			{
				foreach (object obj in this.oO00_.O.().TabPages)
				{
					ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
					if (Operators.CompareString(ooOOoOoOo_O.Name, A_0, true) == 0)
					{
						return ooOOoOoOo_O;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return null;
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x00186470 File Offset: 0x00184670
		internal void <<EMPTY_NAME>>(string A_0, bool A_1 = true, bool A_2 = false)
		{
			OO_00oOO.Tables[A_0].StopRedraw();
			ooOOoOoOo_O ooOOoOoOo_O = new ooOOoOoOo_O(OO_00oOO.Tables[A_0]);
			ooOOoOoOo_O.TabVisible = A_1;
			this.oO00_.O.().TabPages.Add(ooOOoOoOo_O);
			OO_00oOO.Tables[A_0].o0000o0.00_.(true);
			OO_00oOO.Tables[A_0].o.____O_.(A_2);
			OO_00oOO.Tables[A_0].foxGrid.Cols.DefaultSize = 98;
			OO_00oOO.Tables[A_0].ResumeRedraw();
			if (!A_2)
			{
				oO0__0Oo0 oO0__0Oo = OO_00oOO.Tables[A_0].foxGrid;
				int @fixed = oO0__0Oo.Cols.Fixed;
				int num = oO0__0Oo.Cols.Count - 1;
				for (int i = @fixed; i <= num; i++)
				{
					if (oO0__0Oo.Cols[i].DataType == typeof(double) || oO0__0Oo.Cols[i].DataType == typeof(decimal) || oO0__0Oo.Cols[i].DataType == typeof(float))
					{
						oO0__0Oo.Cols[i].Format = "#0.####";
					}
				}
			}
		}

		// Token: 0x06003778 RID: 14200 RVA: 0x001865B0 File Offset: 0x001847B0
		private void <<EMPTY_NAME>>(object A_0, ControlEventArgs A_1)
		{
			if (OO_00oOO.SystemReady)
			{
				this.o_.o0.();
			}
		}

		// Token: 0x06003779 RID: 14201 RVA: 0x001865C0 File Offset: 0x001847C0
		internal void <<EMPTY_NAME>>()
		{
			Foxtable.Table table = OO_00oOO.MainTable;
			if (this.oO00_.O.().SelectedTab != null)
			{
				if (this.oO00_.O.().ShowTabs)
				{
					this.O._Oo_OO_000O. = true;
				}
				if (this.oO00_.O.().SelectedIndex >= 0 && !this.oO00_.O.().SelectedTab.TabVisible)
				{
					int num = this.oO00_.O.().TabPages.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						if (this.oO00_.O.().TabPages[i].TabVisible)
						{
							this.oO00_.O.().SelectedIndex = i;
							return;
						}
					}
				}
				int selectedIndex = this.oO00_.O.().SelectedIndex;
				C1DockingTabPage c1DockingTabPage = null;
				if (selectedIndex >= 0 && this.oO00_.O.().TabPages[selectedIndex].TabVisible)
				{
					c1DockingTabPage = this.oO00_.O.().TabPages[selectedIndex];
				}
				if (c1DockingTabPage != null && OO_00oOO.Tables != null && OO_00oOO.Tables.get_Contains(c1DockingTabPage.Name))
				{
					oO0__0Oo0 oO0__0Oo = OO_00oOO.Tables[c1DockingTabPage.Name].foxGrid;
					if (oO0__0Oo.FindForm() != null)
					{
						if (oO0__0Oo.FindForm() is DropDownForm)
						{
							oO0__0Oo.FindForm().Controls.Clear();
						}
						else if (oO0__0Oo.FindForm() != this)
						{
							oO0__0Oo.FindForm().Close();
							O_0_OoOoO.o0O0Oo_O.oOO0.(oO0__0Oo);
						}
					}
					Foxtable.Table table2 = OO_00oOO.Tables[c1DockingTabPage.Name];
					if (OO_00oOO.MainTable != table2)
					{
						OO_00oOO.MainTable = table2;
						OO_00oOO.MainTable = OO_00oOO.Tables[c1DockingTabPage.Name];
					}
				}
				else
				{
					OO_00oOO.O0O.__00oO00. = null;
					OO_00oOO.CurrentTable = null;
				}
				if (table != OO_00oOO.MainTable)
				{
					Foxtable.Table table3 = OO_00oOO.MainTable;
					SystemEventTypeEnum[] array = new SystemEventTypeEnum[4];
					RuntimeHelpers.InitializeArray(array, fieldof(global::b.o.__.).FieldHandle);
					OO_00oOO.RaiseSystemEvent(table3, array);
					if (OO_00oOO.SystemReady && OO_00oOO.MainTable != null)
					{
						OO_00oOO.MainTable.View.o_._OO0_o__.();
						OO_00oOO.MainTable.View.oo0O.oo_O0__O.();
					}
				}
			}
		}

		// Token: 0x0600377A RID: 14202 RVA: 0x001867B4 File Offset: 0x001849B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (OO_00oOO.SystemReady)
			{
				if (this.oO00_.O.().ShowTabs)
				{
					this.O._Oo_OO_000O. = true;
				}
				this.o_.o0.();
			}
		}

		// Token: 0x0600377B RID: 14203 RVA: 0x001867D8 File Offset: 0x001849D8
		private void <<EMPTY_NAME>>(object A_0, SelectedIndexChangingEventArgs A_1)
		{
			if (OO_00oOO.SystemReady && OO_00oOO.MainTable != null && A_1.NewIndex != -1)
			{
				string name = this.oO00_.O.().TabPages[A_1.NewIndex].Name;
				string a_ = OO_00oOO.MainTable.Name;
				MaintableChangingEventArgs maintableChangingEventArgs = new MaintableChangingEventArgs(a_, name);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "MainTableChanging", new object[]
				{
					maintableChangingEventArgs
				}, false, "项目", false);
				A_1.Cancel = maintableChangingEventArgs.Cancel;
				if (!A_1.Cancel)
				{
					bool flag;
					do
					{
						flag = false;
						try
						{
							foreach (object obj in Application.OpenForms)
							{
								System.Windows.Forms.Form form = (System.Windows.Forms.Form)obj;
								if (form is ef || form is O\u3002\u3000\u3002\u3002\u3000O\u3002O\u30020\u3002\u3000)
								{
									flag = true;
									form.Close();
									break;
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
					}
					while (flag);
				}
			}
		}

		// Token: 0x0600377C RID: 14204 RVA: 0x001868D8 File Offset: 0x00184AD8
		public ji()
		{
			int a_ = 17;
			base..ctor();
			base.FormClosed += this.oOo_Oo.0Oooo.;
			base.FormClosing += this.oOo_Oo.0Oooo.;
			base.KeyDown += this.oOo_Oo.0Oooo.;
			base.Load += this.OO.O00oooO000_.;
			base.SizeChanged += this.O0Ooo.Oo.;
			this.o.0_OO0OO. = null;
			this.OOo0.o. = BooleanEnum.Default;
			this.O.o_O_oo__0. = false;
			this.OOo0.o. = new oOo_o_o00OOO();
			this.O.o_O_oo__0. = DateTime.Now;
			this.OOo0.o. = oo0_0OO00O.b("焯﫽", a_);
			this.OOOoO_o.0_0_0. = oo0_0OO00O.b("焯﫽鶰", a_);
			try
			{
				foreach (string text in OO_00oOO.FileSys.GetFiles(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("\ud9ac잮풰\udeb2킴쒶", a_), Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, new string[]
				{
					oo0_0OO00O.b("螬膮튰芲솴\udfb6\udcb8횺\ud8bc얾", a_)
				}))
				{
					if (text.IndexOf(oo0_0OO00O.b("拒퟿", a_)) <= 0)
					{
						if (Operators.CompareString(OO_00oOO.FileSys.GetName(text), oo0_0OO00O.b("즮ힰ\udab2횴튶许论貼貾蛀뇂ꃄꋆꟈ껌ﻎꗐ믒냔뫖볘ꇚ", a_), true) == 0)
						{
							C1ThemeController.UnregisterTheme(oo0_0OO00O.b("즮ힰ\udab2횴튶许论貼貾蛀뇂ꃄꋆꟈ", a_));
						}
						C1ThemeController.RegisterTheme(text);
					}
				}
			}
			finally
			{
				IEnumerator<string> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			this.o.0_OO0OO. = C1ThemeController.GetThemeByName(oo0_0OO00O.b("즮ힰ\udab2횴튶许论貼貾蛀뇂ꃄꋆꟈ", a_), false).Children[oo0_0OO00O.b("麮\udab2ힴ햶횸햺", a_)].Children[oo0_0OO00O.b("\uddae\udeb0욲어쒶", a_)].Children[oo0_0OO00O.b("삮\udfb0잲", a_)];
			this.o.O0_00.();
			C1ThemeController.ApplicationTheme = oo0_0OO00O.b("ﮬﲮ莰莲蒴蒶ﺸ즺\ud8bc\udabe꿀", a_);
			if (Operators.CompareString(this.oOo_Oo.0Oooo.().Font.Name, O00O0_oo_.O0o.oo_OO0., true) != 0 || this.oOo_Oo.0Oooo.().Font.Size != (float)O00O0_oo_.o0_0.0.)
			{
				this.oOo_Oo.0Oooo.().Font = new Font(O00O0_oo_.O0o.oo_OO0., (float)O00O0_oo_.o0_0.0., this.oOo_Oo.0Oooo.().Font.Style);
			}
			this.oO00_.O.().TabSizeMode = TabSizeModeEnum.Normal;
			Application.Idle += this.oO_0_o_._.;
			OO_00oOO.MainTableChanged += this.O.OOOOO_o__0.;
			OO_00oOO.CurrentTableChanged += this.o.OOo_Oo0O00o.;
			base.Activate();
		}

		// Token: 0x0600377D RID: 14205 RVA: 0x00186B80 File Offset: 0x00184D80
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			int num2;
			int num4;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				Application.Idle -= this.oO_0_o_._.;
				IL_13:
				num = 2;
				OO_00oOO.MainTableChanged -= this.O.OOOOO_o__0.;
				IL_26:
				num = 3;
				OO_00oOO.CurrentTableChanged -= this.o.OOo_Oo0O00o.;
				IL_39:
				num = 4;
				if (DateTime.Compare(Foxtable.My.b.ooOO_.Oo0o00OO.().LastDate, DateTime.Today) == 0)
				{
					goto IL_86;
				}
				IL_51:
				num = 5;
				Foxtable.My.b.ooOO_.Oo0o00OO.().LastDate = DateTime.Today;
				IL_62:
				num = 6;
				Foxtable.My.b.ooOO_.Oo0o00OO.().Count = Foxtable.My.b.ooOO_.Oo0o00OO.().Count + 1;
				IL_7A:
				num = 7;
				Foxtable.My.b.ooOO_.Oo0o00OO.().Save();
				IL_86:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_8D:
				num = 9;
				base.Controls.Clear();
				IL_9B:
				num = 10;
				base.Dispose();
				IL_A4:
				goto IL_11F;
				IL_A6:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_E0:
				goto IL_114;
				IL_E2:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_F2:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_E2;
			}
			IL_114:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_11F:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600377E RID: 14206 RVA: 0x00186CC4 File Offset: 0x00184EC4
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			A_1.Cancel = false;
			if (!OooOOoOOo.O0.0.())
			{
				A_1.Cancel = true;
				return;
			}
			this.OO._O0O00OO0_. = true;
			try
			{
				foreach (object obj in Application.OpenForms)
				{
					System.Windows.Forms.Form form = (System.Windows.Forms.Form)obj;
					if (form is o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o || form is O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000)
					{
						form.Close();
						break;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			string keyName = "HKEY_CURRENT_USER\\Software\\" + o__Oo__OOO0_.o__0__.o0o0O_.(O_0_O_00_.OO00o0O.O0.().Substring(0, 4), "Tick", "Tick");
			object objectValue = RuntimeHelpers.GetObjectValue(c.oo0o__o00O._.().Registry.GetValue(keyName, "LastDate", DateTime.Today));
			DateTime t;
			if (objectValue != null)
			{
				DateTime.TryParse(objectValue.ToString(), out t);
			}
			if (DateTime.Compare(t, DateTime.Today) != 0)
			{
				c.oo0o__o00O._.().Registry.SetValue(keyName, "LastDate", DateTime.Today);
				objectValue = RuntimeHelpers.GetObjectValue(c.oo0o__o00O._.().Registry.GetValue(keyName, "Count", 0));
				int num;
				if (objectValue != null)
				{
					int.TryParse(objectValue.ToString(), out num);
				}
				num++;
				c.oo0o__o00O._.().Registry.SetValue(keyName, "Count", num);
			}
		}

		// Token: 0x0600377F RID: 14207 RVA: 0x00186E30 File Offset: 0x00185030
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.Control && A_1.Shift && A_1.KeyCode == Keys.F12 && OO_00oOO.User.Type == UserTypeEnum.Developer)
			{
				if (MessageBox.Show("需要回到系统菜单吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					Project.OpenSystemMenu();
					return;
				}
			}
			else if (A_1.Control && A_1.Shift && A_1.KeyCode == Keys.F11 && OO_00oOO.User.Type == UserTypeEnum.Developer)
			{
				if (MessageBox.Show("需要回到用户菜单吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					Project.OpenUserMenu();
					return;
				}
			}
			else if (!A_1.Shift & !A_1.Control & !A_1.Alt & A_1.KeyCode == Keys.F1)
			{
				OO_00oOO.ShowHelpWindow();
			}
		}

		// Token: 0x06003780 RID: 14208 RVA: 0x00186EF0 File Offset: 0x001850F0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oOo_Oo.0Oooo.().Selectable = false;
			this.oOo_Oo.0Oooo.().HideAppMenuWithTHR = true;
			if (this.oO00_.O.() == null && this.OOOO_O00.__0.().TabPages.Count == 0)
			{
				this.OOOO_O00.__0.().Width = 0;
			}
			if (base.WindowState == FormWindowState.Normal)
			{
				base.Size = new Size(Math.Max(400, O00O0_oo_.O__o00o0.Ooo..FormWidth), Math.Max(400, O00O0_oo_.O__o00o0.Ooo..FormHeight));
			}
			base.Activate();
			if (this.oO00_.O.() != null)
			{
				C1TopicPage c1TopicPage = this.oO00_.O.().Pages[2];
				int num = O00O0_oo_.OO_0.0o..Count - 1;
				int num2 = 0;
				while (num2 <= num && num2 != O00O0_oo_.OO_0.0o.)
				{
					C1TopicLink c1TopicLink = new C1TopicLink();
					c1TopicLink.Text = Conversions.ToString(num2 + 1) + "." + c.oo0o__o00O._.().FileSystem.GetName(O00O0_oo_.OO_0.0o.[num2]);
					c1TopicLink.ToolTipText = O00O0_oo_.OO_0.0o.[num2];
					c1TopicLink.Tag = "RecenFile";
					c1TopicPage.Links.Add(c1TopicLink);
					num2++;
				}
			}
			if (this.o.0_OO0OO. == 1)
			{
				this.oOo_Oo.0Oooo.().Minimized = false;
			}
			else if (this.o.0_OO0OO. == 2)
			{
				this.oOo_Oo.0Oooo.().Minimized = true;
			}
			this.OoOO__Oo_._. = new ToolTip(this.o_0o_0.o0O__O0.);
		}

		// Token: 0x06003781 RID: 14209 RVA: 0x0018705C File Offset: 0x0018525C
		private void <<EMPTY_NAME>>(object A_0, RibbonEventArgs A_1)
		{
			int a_ = 7;
			int num;
			int num4;
			object obj;
			try
			{
				IL_09:
				ProjectData.ClearProjectError();
				num = 1;
				IL_10:
				int num2 = 2;
				Component component = A_1.Item;
				IL_1A:
				num2 = 3;
				if (Main.O0.oOO00. == null)
				{
					goto IL_1829;
				}
				IL_26:
				num2 = 5;
				string text = A_1.EventType.ToString() + oo0_0OO00O.b("ﲢ", a_);
				IL_51:
				num2 = 6;
				if (OO_00oOO.Forms.ActiveForm == null)
				{
					goto IL_87;
				}
				IL_5F:
				num2 = 7;
				Foxtable.WinForm.Control control = (Foxtable.WinForm.Control)OO_00oOO.Forms.ActiveForm.ActiveControl;
				IL_77:
				num2 = 8;
				if (control == null)
				{
					goto IL_87;
				}
				IL_7D:
				num2 = 9;
				control.WriteValue();
				IL_87:
				num2 = 10;
				if (!(A_1.Item is RibbonListItem) || A_1.EventType != RibbonEventType.Click)
				{
					goto IL_ED;
				}
				IL_A0:
				num2 = 11;
				RibbonListItem ribbonListItem = (RibbonListItem)A_1.Item;
				IL_B0:
				num2 = 12;
				if (ribbonListItem.Tag != null && Operators.CompareString(ribbonListItem.Tag.ToString(), "", true) != 0)
				{
					goto IL_1829;
				}
				IL_D8:
				num2 = 13;
				component = ribbonListItem.Items[0];
				IL_EA:
				ribbonListItem = null;
				IL_ED:
				num2 = 17;
				if (A_1.EventType != RibbonEventType.Click)
				{
					goto IL_111;
				}
				IL_F9:
				num2 = 18;
				if (this.o._0_OO_OO0O.)
				{
					goto IL_1829;
				}
				IL_107:
				num2 = 21;
				this.o._0_OO_OO0O. = true;
				IL_111:
				num2 = 22;
				if (component != this.oOo_Oo.0Oooo.().Qat)
				{
					goto IL_1C4;
				}
				IL_126:
				num2 = 23;
				string a_2 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Qat.Tag);
				IL_146:
				num2 = 24;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_2, null, false, this.OOOoO_o.0_0_0. + oo0_0OO00O.b("䣽먴ᠭ䜽꓂", a_), false);
				IL_172:
				num2 = 25;
				string a_3 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_18D:
				num2 = 26;
				RibbonEventArgs ribbonEventArgs = new RibbonEventArgs(OO_00oOO.QAT);
				IL_19C:
				num2 = 27;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_3, new object[]
				{
					ribbonEventArgs
				}, false, this.OOo0.o., false);
				goto IL_9F7;
				IL_1C4:
				num2 = 29;
				if (component != this.oOo_Oo.0Oooo.().ApplicationMenu)
				{
					goto IL_277;
				}
				IL_1D9:
				num2 = 30;
				string a_4 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().ApplicationMenu.Tag);
				IL_1F9:
				num2 = 31;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_4, null, false, this.OOOoO_o.0_0_0. + oo0_0OO00O.b("꣘⫺笥ﳻ", a_), false);
				IL_225:
				num2 = 32;
				string a_5 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_240:
				num2 = 33;
				RibbonEventArgs ribbonEventArgs2 = new RibbonEventArgs(OO_00oOO.ApplicationMenu);
				IL_24F:
				num2 = 34;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_5, new object[]
				{
					ribbonEventArgs2
				}, false, this.OOo0.o., false);
				goto IL_9F7;
				IL_277:
				num2 = 36;
				if (component != this.oOo_Oo.0Oooo.().ConfigToolBar)
				{
					goto IL_32A;
				}
				IL_28C:
				num2 = 37;
				string a_6 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().ConfigToolBar.Tag);
				IL_2AC:
				num2 = 38;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_6, null, false, this.OOOoO_o.0_0_0. + oo0_0OO00O.b("쯛꣎", a_), false);
				IL_2D8:
				num2 = 39;
				string a_7 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_2F3:
				num2 = 40;
				RibbonEventArgs ribbonEventArgs3 = new RibbonEventArgs(OO_00oOO.ConfigBar);
				IL_302:
				num2 = 41;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_7, new object[]
				{
					ribbonEventArgs3
				}, false, this.OOo0.o., false);
				goto IL_9F7;
				IL_32A:
				num2 = 43;
				if (component != this.oOo_Oo.0Oooo.().TopToolBar)
				{
					goto IL_3DD;
				}
				IL_33F:
				num2 = 44;
				string a_8 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().TopToolBar.Tag);
				IL_35F:
				num2 = 45;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_8, null, false, this.OOOoO_o.0_0_0. + oo0_0OO00O.b("ꧬ䃹탷ꛀ", a_), false);
				IL_38B:
				num2 = 46;
				string a_9 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_3A6:
				num2 = 47;
				RibbonEventArgs ribbonEventArgs4 = new RibbonEventArgs(OO_00oOO.TopToolBar);
				IL_3B5:
				num2 = 48;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_9, new object[]
				{
					ribbonEventArgs4
				}, false, this.OOo0.o., false);
				goto IL_9F7;
				IL_3DD:
				num2 = 50;
				if (component != this.oOo_Oo.0Oooo.().BottomToolBar)
				{
					goto IL_490;
				}
				IL_3F2:
				num2 = 51;
				string a_10 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().BottomToolBar.Tag);
				IL_412:
				num2 = 52;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_10, null, false, this.OOOoO_o.0_0_0. + oo0_0OO00O.b("꣬䃹탷ꛀ", a_), false);
				IL_43E:
				num2 = 53;
				string a_11 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_459:
				num2 = 54;
				RibbonEventArgs ribbonEventArgs5 = new RibbonEventArgs(OO_00oOO.BottomToolBar);
				IL_468:
				num2 = 55;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_11, new object[]
				{
					ribbonEventArgs5
				}, false, this.OOo0.o., false);
				goto IL_9F7;
				IL_490:
				num2 = 57;
				if (!(component is RibbonToggleButton))
				{
					goto IL_556;
				}
				IL_49F:
				num2 = 58;
				ToggleButton toggleButton = new ToggleButton((RibbonToggleButton)component);
				IL_4B0:
				num2 = 59;
				RibbonToggleButtonEventArgs ribbonToggleButtonEventArgs = new RibbonToggleButtonEventArgs(toggleButton);
				IL_4BC:
				num2 = 60;
				string a_12 = text + Conversions.ToString(toggleButton.oOoo.oO__OO_O..Tag);
				IL_4D8:
				num2 = 61;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_12, new object[]
				{
					ribbonToggleButtonEventArgs
				}, false, this.OOOoO_o.0_0_0. + toggleButton.Name, false);
				IL_507:
				num2 = 62;
				RibbonEventArgs ribbonEventArgs6 = new RibbonEventArgs(toggleButton);
				IL_513:
				num2 = 63;
				string a_13 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_52E:
				num2 = 64;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_13, new object[]
				{
					ribbonEventArgs6
				}, false, this.OOo0.o., false);
				goto IL_9F7;
				IL_556:
				num2 = 66;
				if (!(component is RibbonCheckBox))
				{
					goto IL_61C;
				}
				IL_565:
				num2 = 67;
				Foxtable.RibbonMenu.CheckBox checkBox = new Foxtable.RibbonMenu.CheckBox((RibbonCheckBox)component);
				IL_576:
				num2 = 68;
				RibbonCheckBoxEventArgs ribbonCheckBoxEventArgs = new RibbonCheckBoxEventArgs(checkBox);
				IL_582:
				num2 = 69;
				string a_14 = text + Conversions.ToString(checkBox.o_Oo0.Oo_00..Tag);
				IL_59E:
				num2 = 70;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_14, new object[]
				{
					ribbonCheckBoxEventArgs
				}, false, this.OOOoO_o.0_0_0. + checkBox.Name, false);
				IL_5CD:
				num2 = 71;
				RibbonEventArgs ribbonEventArgs7 = new RibbonEventArgs(checkBox);
				IL_5D9:
				num2 = 72;
				string a_15 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_5F4:
				num2 = 73;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_15, new object[]
				{
					ribbonEventArgs7
				}, false, this.OOo0.o., false);
				goto IL_9F7;
				IL_61C:
				num2 = 75;
				if (!(component is oO0_o0o_oo0O))
				{
					goto IL_802;
				}
				IL_62B:
				num2 = 76;
				Gallery gallery = new Gallery((oO0_o0o_oo0O)component);
				IL_63C:
				num2 = 77;
				RibbonGalleryEventArgs ribbonGalleryEventArgs = new RibbonGalleryEventArgs(gallery, new GalleryItem(((oO0_o0o_oo0O)component).SelectedItem));
				IL_659:
				num2 = 78;
				if (Operators.CompareString(text, oo0_0OO00O.b("삤쮦첨좪\ud9ac쪮햰者\udbb4펶\udcb8쎺ﺼힾꃀ귂ꋄꋆ귈铊", a_), true) != 0)
				{
					goto IL_768;
				}
				IL_676:
				num2 = 79;
				if (!((oO0_o0o_oo0O)component).ooOO.00__0.())
				{
					goto IL_70B;
				}
				IL_68A:
				num2 = 80;
				if (((oO0_o0o_oo0O)component).SelectedItem == null)
				{
					goto IL_9F7;
				}
				IL_69E:
				num2 = 81;
				((oO0_o0o_oo0O)component).SelectedIndex = -1;
				IL_6AE:
				num2 = 82;
				string a_16 = oo0_0OO00O.b("톤슦쒨솬욮튰\ud8b2", a_) + Conversions.ToString(gallery.O0OOOOOO.o_..Tag);
				IL_6D7:
				num2 = 83;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_16, new object[]
				{
					ribbonGalleryEventArgs
				}, false, this.OOOoO_o.0_0_0. + gallery.Name, false);
				goto IL_9F7;
				IL_70B:
				num2 = 85;
				a_16 = oo0_0OO00O.b("톤슦쒨좬쎮풰킲솴튶\uddb8", a_) + Conversions.ToString(gallery.O0OOOOOO.o_..Tag);
				IL_734:
				num2 = 86;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_16, new object[]
				{
					ribbonGalleryEventArgs
				}, false, this.OOOoO_o.0_0_0. + gallery.Name, false);
				goto IL_9F7;
				IL_768:
				num2 = 88;
				string a_17 = text + Conversions.ToString(gallery.O0OOOOOO.o_..Tag);
				IL_784:
				num2 = 89;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_17, new object[]
				{
					ribbonGalleryEventArgs
				}, false, this.OOOoO_o.0_0_0. + gallery.Name, false);
				IL_7B3:
				num2 = 90;
				RibbonEventArgs ribbonEventArgs8 = new RibbonEventArgs(gallery);
				IL_7BF:
				num2 = 91;
				string a_18 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_7DA:
				num2 = 92;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_18, new object[]
				{
					ribbonEventArgs8
				}, false, this.OOo0.o., false);
				goto IL_9F7;
				IL_802:
				num2 = 94;
				if (!(component is RibbonButton))
				{
					goto IL_9F7;
				}
				IL_811:
				num2 = 95;
				if (OO_00oOO.CurrentTable == null || Operators.CompareString(A_1.EventType.ToString(), oo0_0OO00O.b("즤캦쪨삪", a_), true) != 0)
				{
					goto IL_873;
				}
				IL_846:
				num2 = 96;
				oO0__0Oo0 oO0__0Oo = OO_00oOO.CurrentTable.foxGrid;
				IL_855:
				num2 = 97;
				if (oO0__0Oo.Editor == null)
				{
					goto IL_870;
				}
				IL_861:
				num2 = 98;
				if (!oO0__0Oo.FinishEditing())
				{
					goto IL_1829;
				}
				IL_870:
				oO0__0Oo = null;
				IL_873:
				num2 = 101;
				if (base.ActiveControl == null || !(base.ActiveControl.Parent is O0_OooO_o__))
				{
					goto IL_8C3;
				}
				IL_890:
				num2 = 102;
				O0_OooO_o__ o0_OooO_o__ = (O0_OooO_o__)base.ActiveControl.Parent;
				IL_8A5:
				num2 = 103;
				if (o0_OooO_o__.Editor == null)
				{
					goto IL_8C0;
				}
				IL_8B1:
				num2 = 104;
				if (!o0_OooO_o__.FinishEditing())
				{
					goto IL_1829;
				}
				IL_8C0:
				o0_OooO_o__ = null;
				IL_8C3:
				num2 = 107;
				Foxtable.RibbonMenu.Button button = new Foxtable.RibbonMenu.Button((RibbonButton)component);
				IL_8D4:
				num2 = 108;
				if (Operators.CompareString(button.Name, oo0_0OO00O.b("쪤\udfa6쒪사쪮욲솴쎶횸햺", a_), true) == 0)
				{
					goto IL_1829;
				}
				IL_8F7:
				num2 = 110;
				if (!(button.o_Oo0.Oo_00..Tag is string))
				{
					goto IL_964;
				}
				IL_90D:
				num2 = 111;
				RibbonButtonEventArgs ribbonButtonEventArgs = new RibbonButtonEventArgs(button);
				IL_919:
				num2 = 112;
				string a_19 = text + Conversions.ToString(button.o_Oo0.Oo_00..Tag);
				IL_935:
				num2 = 113;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_19, new object[]
				{
					ribbonButtonEventArgs
				}, false, this.OOOoO_o.0_0_0. + button.Name, false);
				IL_964:
				num2 = 114;
				RibbonEventArgs ribbonEventArgs9 = new RibbonEventArgs(button);
				IL_970:
				num2 = 115;
				string a_20 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_98B:
				num2 = 116;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_20, new object[]
				{
					ribbonEventArgs9
				}, false, this.OOo0.o., false);
				IL_9AE:
				num2 = 117;
				if ((DateTime.Now - this.OOo0.o.).TotalMinutes <= (double)(4 + DateTime.Today.DayOfWeek))
				{
					goto IL_9F7;
				}
				IL_9DD:
				num2 = 118;
				if (this.O.o_O_oo__0.)
				{
					goto IL_9F7;
				}
				IL_9E8:
				num2 = 119;
				this.oOo_Oo.0Oooo.().Enabled = false;
				IL_9F7:
				num2 = 120;
				if (!(component is RibbonColorPicker))
				{
					goto IL_ABD;
				}
				IL_A06:
				num2 = 121;
				Foxtable.RibbonMenu.ColorPicker colorPicker = new Foxtable.RibbonMenu.ColorPicker((RibbonColorPicker)component);
				IL_A17:
				num2 = 122;
				RibbonColorPickerEventArgs ribbonColorPickerEventArgs = new RibbonColorPickerEventArgs(colorPicker);
				IL_A23:
				num2 = 123;
				string a_21 = text + Conversions.ToString(colorPicker.o_Oo0.Oo_00..Tag);
				IL_A3F:
				num2 = 124;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_21, new object[]
				{
					ribbonColorPickerEventArgs
				}, false, this.OOOoO_o.0_0_0. + colorPicker.Name, false);
				IL_A6E:
				num2 = 125;
				RibbonEventArgs ribbonEventArgs10 = new RibbonEventArgs(colorPicker);
				IL_A7A:
				num2 = 126;
				string a_22 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_A95:
				num2 = 127;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_22, new object[]
				{
					ribbonEventArgs10
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_ABD:
				num2 = 129;
				if (!(component is RibbonSplitButton))
				{
					goto IL_B9B;
				}
				IL_ACF:
				num2 = 130;
				SplitButton splitButton = new SplitButton((RibbonSplitButton)component);
				IL_AE3:
				num2 = 131;
				RibbonSplitButtonEventArgs ribbonSplitButtonEventArgs = new RibbonSplitButtonEventArgs(splitButton);
				IL_AF2:
				num2 = 132;
				string a_23 = text + Conversions.ToString(splitButton.o._0oO..Tag);
				IL_B11:
				num2 = 133;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_23, new object[]
				{
					ribbonSplitButtonEventArgs
				}, false, this.OOOoO_o.0_0_0. + splitButton.Name, false);
				IL_B43:
				num2 = 134;
				RibbonEventArgs ribbonEventArgs11 = new RibbonEventArgs(splitButton);
				IL_B52:
				num2 = 135;
				string a_24 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_B70:
				num2 = 136;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_24, new object[]
				{
					ribbonEventArgs11
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_B9B:
				num2 = 138;
				if (!(component is RibbonLabel))
				{
					goto IL_C79;
				}
				IL_BAD:
				num2 = 139;
				Foxtable.RibbonMenu.Label label = new Foxtable.RibbonMenu.Label((RibbonLabel)component);
				IL_BC1:
				num2 = 140;
				RibbonLabelEventArgs ribbonLabelEventArgs = new RibbonLabelEventArgs(label);
				IL_BD0:
				num2 = 141;
				string a_25 = text + Conversions.ToString(label.ooO0O0o.O..Tag);
				IL_BEF:
				num2 = 142;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_25, new object[]
				{
					ribbonLabelEventArgs
				}, false, this.OOOoO_o.0_0_0. + label.Name, false);
				IL_C21:
				num2 = 143;
				RibbonEventArgs ribbonEventArgs12 = new RibbonEventArgs(label);
				IL_C30:
				num2 = 144;
				string a_26 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_C4E:
				num2 = 145;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_26, new object[]
				{
					ribbonEventArgs12
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_C79:
				num2 = 147;
				if (!(component is RibbonTextBox))
				{
					goto IL_D57;
				}
				IL_C8B:
				num2 = 148;
				Foxtable.RibbonMenu.TextBox textBox = new Foxtable.RibbonMenu.TextBox((RibbonTextBox)component);
				IL_C9F:
				num2 = 149;
				RibbonTextBoxEventArgs ribbonTextBoxEventArgs = new RibbonTextBoxEventArgs(textBox);
				IL_CAE:
				num2 = 150;
				string a_27 = text + Conversions.ToString(textBox.oOoo.oO__OO_O..Tag);
				IL_CCD:
				num2 = 151;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_27, new object[]
				{
					ribbonTextBoxEventArgs
				}, false, this.OOOoO_o.0_0_0. + textBox.Name, false);
				IL_CFF:
				num2 = 152;
				RibbonEventArgs ribbonEventArgs13 = new RibbonEventArgs(textBox);
				IL_D0E:
				num2 = 153;
				string a_28 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_D2C:
				num2 = 154;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_28, new object[]
				{
					ribbonEventArgs13
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_D57:
				num2 = 156;
				if (!(component is RibbonDatePicker))
				{
					goto IL_E35;
				}
				IL_D69:
				num2 = 157;
				DatePicker datePicker = new DatePicker((RibbonDatePicker)component);
				IL_D7D:
				num2 = 158;
				RibbonDatePickerEventArgs ribbonDatePickerEventArgs = new RibbonDatePickerEventArgs(datePicker);
				IL_D8C:
				num2 = 159;
				string a_29 = text + Conversions.ToString(datePicker.OO._0..Tag);
				IL_DAB:
				num2 = 160;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_29, new object[]
				{
					ribbonDatePickerEventArgs
				}, false, this.OOOoO_o.0_0_0. + datePicker.Name, false);
				IL_DDD:
				num2 = 161;
				RibbonEventArgs ribbonEventArgs14 = new RibbonEventArgs(datePicker);
				IL_DEC:
				num2 = 162;
				string a_30 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_E0A:
				num2 = 163;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_30, new object[]
				{
					ribbonEventArgs14
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_E35:
				num2 = 165;
				if (!(component is RibbonTimePicker))
				{
					goto IL_F13;
				}
				IL_E47:
				num2 = 166;
				TimePicker timePicker = new TimePicker((RibbonTimePicker)component);
				IL_E5B:
				num2 = 167;
				RibbonTimePickerEventArgs ribbonTimePickerEventArgs = new RibbonTimePickerEventArgs(timePicker);
				IL_E6A:
				num2 = 168;
				string a_31 = text + Conversions.ToString(timePicker.oOoo.oO__OO_O..Tag);
				IL_E89:
				num2 = 169;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_31, new object[]
				{
					ribbonTimePickerEventArgs
				}, false, this.OOOoO_o.0_0_0. + timePicker.Name, false);
				IL_EBB:
				num2 = 170;
				RibbonEventArgs ribbonEventArgs15 = new RibbonEventArgs(timePicker);
				IL_ECA:
				num2 = 171;
				string a_32 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_EE8:
				num2 = 172;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_32, new object[]
				{
					ribbonEventArgs15
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_F13:
				num2 = 174;
				if (!(component is RibbonTrackBar))
				{
					goto IL_FF1;
				}
				IL_F25:
				num2 = 175;
				Foxtable.RibbonMenu.TrackBar trackBar = new Foxtable.RibbonMenu.TrackBar((RibbonTrackBar)component);
				IL_F39:
				num2 = 176;
				RibbonTrackBarEventArgs ribbonTrackBarEventArgs = new RibbonTrackBarEventArgs(trackBar);
				IL_F48:
				num2 = 177;
				string a_33 = text + Conversions.ToString(trackBar.O0.0O_0o_o_O_..Tag);
				IL_F67:
				num2 = 178;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_33, new object[]
				{
					ribbonTrackBarEventArgs
				}, false, this.OOOoO_o.0_0_0. + trackBar.Name, false);
				IL_F99:
				num2 = 179;
				RibbonEventArgs ribbonEventArgs16 = new RibbonEventArgs(trackBar);
				IL_FA8:
				num2 = 180;
				string a_34 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_FC6:
				num2 = 181;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_34, new object[]
				{
					ribbonEventArgs16
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_FF1:
				num2 = 183;
				if (!(component is RibbonNumericBox))
				{
					goto IL_10CF;
				}
				IL_1003:
				num2 = 184;
				NumericBox numericBox = new NumericBox((RibbonNumericBox)component);
				IL_1017:
				num2 = 185;
				RibbonNumericBoxEventArgs ribbonNumericBoxEventArgs = new RibbonNumericBoxEventArgs(numericBox);
				IL_1026:
				num2 = 186;
				string a_35 = text + Conversions.ToString(numericBox.ooO0O0o.O..Tag);
				IL_1045:
				num2 = 187;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_35, new object[]
				{
					ribbonNumericBoxEventArgs
				}, false, this.OOOoO_o.0_0_0. + numericBox.Name, false);
				IL_1077:
				num2 = 188;
				RibbonEventArgs ribbonEventArgs17 = new RibbonEventArgs(numericBox);
				IL_1086:
				num2 = 189;
				string a_36 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_10A4:
				num2 = 190;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_36, new object[]
				{
					ribbonEventArgs17
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_10CF:
				num2 = 192;
				if (!(component is RibbonProgressBar))
				{
					goto IL_11AD;
				}
				IL_10E1:
				num2 = 193;
				Foxtable.RibbonMenu.ProgressBar progressBar = new Foxtable.RibbonMenu.ProgressBar((RibbonProgressBar)component);
				IL_10F5:
				num2 = 194;
				RibbonProgressBarEventArgs ribbonProgressBarEventArgs = new RibbonProgressBarEventArgs(progressBar);
				IL_1104:
				num2 = 195;
				string a_37 = text + Conversions.ToString(progressBar.ooO0O0o.O..Tag);
				IL_1123:
				num2 = 196;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_37, new object[]
				{
					ribbonProgressBarEventArgs
				}, false, this.OOOoO_o.0_0_0. + progressBar.Name, false);
				IL_1155:
				num2 = 197;
				RibbonEventArgs ribbonEventArgs18 = new RibbonEventArgs(progressBar);
				IL_1164:
				num2 = 198;
				string a_38 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_1182:
				num2 = 199;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_38, new object[]
				{
					ribbonEventArgs18
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_11AD:
				num2 = 201;
				if (!(component is RibbonFontComboBox))
				{
					goto IL_128B;
				}
				IL_11BF:
				num2 = 202;
				FontComboBox fontComboBox = new FontComboBox((RibbonFontComboBox)component);
				IL_11D3:
				num2 = 203;
				RibbonFontComboBoxEventArgs ribbonFontComboBoxEventArgs = new RibbonFontComboBoxEventArgs(fontComboBox);
				IL_11E2:
				num2 = 204;
				string a_39 = text + Conversions.ToString(fontComboBox.O0OOOOOO.o_..Tag);
				IL_1201:
				num2 = 205;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_39, new object[]
				{
					ribbonFontComboBoxEventArgs
				}, false, this.OOOoO_o.0_0_0. + fontComboBox.Name, false);
				IL_1233:
				num2 = 206;
				RibbonEventArgs ribbonEventArgs19 = new RibbonEventArgs(fontComboBox);
				IL_1242:
				num2 = 207;
				string a_40 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_1260:
				num2 = 208;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_40, new object[]
				{
					ribbonEventArgs19
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_128B:
				num2 = 210;
				if (!(component is RibbonComboBox))
				{
					goto IL_1369;
				}
				IL_129D:
				num2 = 211;
				Foxtable.RibbonMenu.ComboBox comboBox = new Foxtable.RibbonMenu.ComboBox((RibbonComboBox)component);
				IL_12B1:
				num2 = 212;
				RibbonComboBoxEventArgs ribbonComboBoxEventArgs = new RibbonComboBoxEventArgs(comboBox);
				IL_12C0:
				num2 = 213;
				string a_41 = text + Conversions.ToString(comboBox.o_Oo0.Oo_00..Tag);
				IL_12DF:
				num2 = 214;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_41, new object[]
				{
					ribbonComboBoxEventArgs
				}, false, this.OOOoO_o.0_0_0. + comboBox.Name, false);
				IL_1311:
				num2 = 215;
				RibbonEventArgs ribbonEventArgs20 = new RibbonEventArgs(comboBox);
				IL_1320:
				num2 = 216;
				string a_42 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_133E:
				num2 = 217;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_42, new object[]
				{
					ribbonEventArgs20
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_1369:
				num2 = 219;
				if (!(component is RibbonMenu))
				{
					goto IL_1447;
				}
				IL_137B:
				num2 = 220;
				MenuButton menuButton = new MenuButton((RibbonMenu)component);
				IL_138F:
				num2 = 221;
				RibbonMenuButtonEventArgs ribbonMenuButtonEventArgs = new RibbonMenuButtonEventArgs(menuButton);
				IL_139E:
				num2 = 222;
				string a_43 = text + Conversions.ToString(menuButton.ooO0O0o.O..Tag);
				IL_13BD:
				num2 = 223;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_43, new object[]
				{
					ribbonMenuButtonEventArgs
				}, false, this.OOOoO_o.0_0_0. + menuButton.Name, false);
				IL_13EF:
				num2 = 224;
				RibbonEventArgs ribbonEventArgs21 = new RibbonEventArgs(menuButton);
				IL_13FE:
				num2 = 225;
				string a_44 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_141C:
				num2 = 226;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_44, new object[]
				{
					ribbonEventArgs21
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_1447:
				num2 = 228;
				if (!(component is RibbonToolBar))
				{
					goto IL_1525;
				}
				IL_1459:
				num2 = 229;
				Foxtable.RibbonMenu.ToolBar toolBar = new Foxtable.RibbonMenu.ToolBar((RibbonToolBar)component);
				IL_146D:
				num2 = 230;
				RibbonToolBarEventArgs ribbonToolBarEventArgs = new RibbonToolBarEventArgs(toolBar);
				IL_147C:
				num2 = 231;
				string a_45 = text + Conversions.ToString(toolBar.O0.0O_0o_o_O_..Tag);
				IL_149B:
				num2 = 232;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_45, new object[]
				{
					ribbonToolBarEventArgs
				}, false, this.OOOoO_o.0_0_0. + toolBar.Name, false);
				IL_14CD:
				num2 = 233;
				RibbonEventArgs ribbonEventArgs22 = new RibbonEventArgs(toolBar);
				IL_14DC:
				num2 = 234;
				string a_46 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_14FA:
				num2 = 235;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_46, new object[]
				{
					ribbonEventArgs22
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_1525:
				num2 = 237;
				if (!(component is RibbonToggleGroup))
				{
					goto IL_1603;
				}
				IL_1537:
				num2 = 238;
				ToggleGroup toggleGroup = new ToggleGroup((RibbonToggleGroup)component);
				IL_154B:
				num2 = 239;
				RibbonToggleGroupEventArgs ribbonToggleGroupEventArgs = new RibbonToggleGroupEventArgs(toggleGroup);
				IL_155A:
				num2 = 240;
				string a_47 = text + Conversions.ToString(toggleGroup.O0.0O_0o_o_O_..Tag);
				IL_1579:
				num2 = 241;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_47, new object[]
				{
					ribbonToggleGroupEventArgs
				}, false, this.OOOoO_o.0_0_0. + toggleGroup.Name, false);
				IL_15AB:
				num2 = 242;
				RibbonEventArgs ribbonEventArgs23 = new RibbonEventArgs(toggleGroup);
				IL_15BA:
				num2 = 243;
				string a_48 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_15D8:
				num2 = 244;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_48, new object[]
				{
					ribbonEventArgs23
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_1603:
				num2 = 246;
				if (!(component is RibbonGroup))
				{
					goto IL_16E1;
				}
				IL_1615:
				num2 = 247;
				Group group = new Group((RibbonGroup)component);
				IL_1629:
				num2 = 248;
				RibbonGroupEventArgs ribbonGroupEventArgs = new RibbonGroupEventArgs(group);
				IL_1638:
				num2 = 249;
				string a_49 = text + Conversions.ToString(group.ooO0O0o.O..Tag);
				IL_1657:
				num2 = 250;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_49, new object[]
				{
					ribbonGroupEventArgs
				}, false, this.OOOoO_o.0_0_0. + group.Name, false);
				IL_1689:
				num2 = 251;
				RibbonEventArgs ribbonEventArgs24 = new RibbonEventArgs(group);
				IL_1698:
				num2 = 252;
				string a_50 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_16B6:
				num2 = 253;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_50, new object[]
				{
					ribbonEventArgs24
				}, false, this.OOo0.o., false);
				goto IL_17BA;
				IL_16E1:
				num2 = 255;
				if (!(component is RibbonTab))
				{
					goto IL_17BA;
				}
				IL_16F3:
				num2 = 256;
				Tab tab = new Tab((RibbonTab)component);
				IL_1707:
				num2 = 257;
				RibbonTabEventArgs ribbonTabEventArgs = new RibbonTabEventArgs(tab);
				IL_1716:
				num2 = 258;
				string a_51 = text + Conversions.ToString(tab.oOoo.oO__OO_O..Tag);
				IL_1735:
				num2 = 259;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_51, new object[]
				{
					ribbonTabEventArgs
				}, false, this.OOOoO_o.0_0_0. + tab.Name, false);
				IL_1767:
				num2 = 260;
				RibbonEventArgs ribbonEventArgs25 = new RibbonEventArgs(tab);
				IL_1776:
				num2 = 261;
				string a_52 = text + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_1794:
				num2 = 262;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_52, new object[]
				{
					ribbonEventArgs25
				}, false, this.OOo0.o., false);
				IL_17BA:
				num2 = 263;
				RibbonEventType eventType = A_1.EventType;
				if (eventType <= RibbonEventType.PressedChanged)
				{
					if (eventType > RibbonEventType.Click && eventType != RibbonEventType.PressedChanged)
					{
						goto IL_180D;
					}
				}
				else if (eventType != RibbonEventType.SelectTab && eventType - RibbonEventType.ChangeCommitted > 1)
				{
					goto IL_180D;
				}
				IL_17E9:
				num2 = 265;
				if (!(component is RibbonCheckBox) && A_1.EventType != RibbonEventType.Click)
				{
					goto IL_180D;
				}
				IL_1801:
				num2 = 266;
				this.oOo00.o.();
				IL_180D:
				num2 = 268;
				if (A_1.EventType != RibbonEventType.Click)
				{
					goto IL_1829;
				}
				IL_181C:
				num2 = 269;
				this.o._0_OO_OO0O. = false;
				IL_1829:
				goto IL_1CB3;
				IL_182E:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_1C74:
				goto IL_1CA8;
				IL_1C76:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1C86:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1C76;
			}
			IL_1CA8:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1CB3:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x00188D40 File Offset: 0x00186F40
		internal void <<EMPTY_NAME>>()
		{
			if (this.o_0o_0.o0O__O0. != null && this.o_0o_0.o0O__O0..FindForm() != null && this.o_0o_0.o0O__O0. is O_OoO)
			{
				if (this.o_0o_0.o0O__O0..DataBindings.Count > 0)
				{
					if (this.o_0o_0.o0O__O0. is C1TextBox)
					{
						((C1TextBox)this.o_0o_0.o0O__O0.).UpdateValueWithCurrentText();
					}
					this.o_0o_0.o0O__O0..DataBindings[0].WriteValue();
					this.o_0o_0.o0O__O0..DataBindings[0].BindingManagerBase.EndCurrentEdit();
				}
				((O_OoO)this.o_0o_0.o0O__O0.).SetReadOnlyProperty();
			}
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x00188DE4 File Offset: 0x00186FE4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num5;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (this.o_.oo_0o00O_. || !OO_00oOO.SystemReady)
				{
					goto IL_39;
				}
				IL_18:
				num2 = 3;
				this.o_.oo_0o00O_. = true;
				IL_21:
				num2 = 4;
				this.O.0o_Oo0__.();
				IL_29:
				num2 = 5;
				o0000O___0.o_0o_.0ooooo.();
				IL_30:
				num2 = 6;
				this.o_.oo_0o00O_. = false;
				IL_39:
				num2 = 7;
				if (this.O_00_ooO_o_.O. == null)
				{
					Interlocked.CompareExchange<StaticLocalInitFlag>(ref this.O_00_ooO_o_.O., new StaticLocalInitFlag(), null);
				}
				bool flag = false;
				try
				{
					Monitor.Enter(this.O_00_ooO_o_.O., ref flag);
					if (this.O_00_ooO_o_.O..State == 0)
					{
						this.O_00_ooO_o_.O..State = 2;
						this.O__o_o_O_0O._. = 0;
					}
					else if (this.O_00_ooO_o_.O..State == 2)
					{
						throw new IncompleteInitialization();
					}
				}
				finally
				{
					this.O_00_ooO_o_.O..State = 1;
					if (flag)
					{
						Monitor.Exit(this.O_00_ooO_o_.O.);
					}
				}
				IL_B7:
				num2 = 8;
				if (this.OOOoO_o.0_0_0. != 0 || (DateTime.Now - this.OOo0.o.).TotalSeconds <= 1.0 || !OO_00oOO.SystemReady)
				{
					goto IL_1C8;
				}
				IL_F5:
				num2 = 9;
				this.OOOoO_o.0_0_0. = Conversions.ToInteger(OO_00oOO.Registry.GetValue("HKEY_CURRENT_USER\\Software\\Foxtable", "FirstTime", 0));
				IL_11D:
				num2 = 10;
				if (this.OOOoO_o.0_0_0. != 0)
				{
					goto IL_1C8;
				}
				IL_12B:
				num2 = 11;
				this.OOOoO_o.0_0_0. = 1;
				IL_135:
				num2 = 12;
				if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) != 0)
				{
					goto IL_1C8;
				}
				IL_14A:
				num2 = 13;
				OO_00oOO.Registry.SetValue("HKEY_CURRENT_USER\\Software\\Foxtable", "FirstTime", 1);
				IL_167:
				num2 = 14;
				if (!OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + "CaseStudy\\基本功能演示" + o0oO0O0_0__.O_oOoOoo._O.()))
				{
					goto IL_1C8;
				}
				IL_18A:
				num2 = 15;
				MessageBox.Show("您这是第一次使用Foxtable，为了让您对此产品有一个基本的了解，将打开一个基本功能演示文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_1A0:
				num2 = 16;
				Project.Open(O00O0_oo_.Ooo_Oo.O0ooO.() + "CaseStudy\\基本功能演示" + o0oO0O0_0__.O_oOoOoo._O.(), new string[0]);
				goto IL_A95;
				IL_1C8:
				num2 = 18;
				if (!this.O._Oo_OO_000O. || !OO_00oOO.SystemReady)
				{
					goto IL_1FC;
				}
				IL_1DA:
				num2 = 19;
				this.O._Oo_OO_000O. = false;
				IL_1E4:
				num2 = 20;
				if (!OO_00oOO.TableCaptionVisible)
				{
					goto IL_1FC;
				}
				IL_1EE:
				num2 = 21;
				this.oO00_.O.().ScrollToSelectedTab();
				IL_1FC:
				num2 = 22;
				if (base.ActiveControl == this.oOo_Oo.0Oooo.() || base.ActiveControl == null)
				{
					goto IL_2F2;
				}
				IL_21B:
				num2 = 23;
				if (base.ActiveControl.CanFocus)
				{
					goto IL_2CE;
				}
				IL_22E:
				num2 = 24;
				if (OO_00oOO.CurrentTable == null || !OO_00oOO.CurrentTable.foxGrid.CanFocus || !Main.O0.oOO00..Visible)
				{
					goto IL_27F;
				}
				IL_255:
				num2 = 25;
				if (OO_00oOO.CurrentTable.foxGrid.FindForm() != this)
				{
					goto IL_2CE;
				}
				IL_26A:
				num2 = 26;
				OO_00oOO.CurrentTable.foxGrid.Focus();
				goto IL_2CE;
				IL_27F:
				num2 = 28;
				if (OO_00oOO.MainTable == null || !OO_00oOO.MainTable.foxGrid.CanFocus || !Main.O0.oOO00..Visible)
				{
					goto IL_2CE;
				}
				IL_2A6:
				num2 = 29;
				if (OO_00oOO.CurrentTable.foxGrid.FindForm() != this)
				{
					goto IL_2CE;
				}
				IL_2BB:
				num2 = 30;
				OO_00oOO.MainTable.foxGrid.Focus();
				IL_2CE:
				num2 = 31;
				if (!base.ActiveControl.CanFocus)
				{
					goto IL_2F2;
				}
				IL_2DE:
				num2 = 32;
				this.o_0o_0.o0O__O0. = O0_0_O__.oO.0oO_0O.(base.Controls);
				IL_2F2:
				num2 = 33;
				if (OO_00oOO.DataTables == null)
				{
					goto IL_397;
				}
				IL_2FF:
				num2 = 34;
				IEnumerator<DataTable> enumerator = OO_00oOO.DataTables.GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataTable dataTable = enumerator.Current;
					IL_319:
					num2 = 35;
					if (dataTable.oO0__.o0O0O.)
					{
						IL_325:
						num2 = 36;
						if (OO_00oOO.SystemReady && !O00O0_oo_.Oo.__O.)
						{
							IL_336:
							num2 = 37;
							dataTable.oO0__.o0O0O. = false;
							IL_341:
							num2 = 38;
							dataTable.o0_O_O_00.o0_.();
						}
					}
					IL_34B:
					num2 = 39;
					if (dataTable.OO0OoO.O0oO_O_.)
					{
						IL_357:
						num2 = 40;
						if (OO_00oOO.SystemReady && !O00O0_oo_.Oo.__O.)
						{
							IL_368:
							num2 = 41;
							dataTable.OO0OoO.O0oO_O_. = false;
							IL_373:
							num2 = 42;
							dataTable.oO._OO_0__0o.();
						}
					}
					IL_37D:
					num2 = 43;
				}
				IL_389:
				num2 = 44;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_397:
				num2 = 45;
				if (OO_00oOO.MainTable == null || OO_00oOO.CurrentTable == null)
				{
					goto IL_987;
				}
				IL_3AE:
				num2 = 46;
				if (!this.o00.oOOo0oOo_. || this.OoOO_o00._. % 3 != 0)
				{
					goto IL_453;
				}
				IL_3C9:
				num2 = 47;
				this.o00.oOOo0oOo_. = false;
				IL_3D3:
				num2 = 48;
				IEnumerator<Foxtable.WinForm.Form> enumerator2 = OO_00oOO.Forms.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					Foxtable.WinForm.Form form = enumerator2.Current;
					IL_3ED:
					num2 = 49;
					if (form.Opened)
					{
						IL_3F9:
						num2 = 50;
						IEnumerator<Foxtable.WinForm.Control> enumerator3 = form.Controls.GetEnumerator();
						while (enumerator3.MoveNext())
						{
							Foxtable.WinForm.Control control = enumerator3.Current;
							IL_415:
							num2 = 51;
							control.RefrshReadonly();
							IL_41F:
							num2 = 52;
						}
						IL_42B:
						num2 = 53;
						if (enumerator3 != null)
						{
							enumerator3.Dispose();
						}
					}
					IL_439:
					num2 = 54;
				}
				IL_445:
				num2 = 55;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_453:
				num2 = 56;
				oO0__0Oo0 oO0__0Oo = OO_00oOO.MainTable.foxGrid;
				IL_462:
				num2 = 57;
				if (oO0__0Oo.Row >= oO0__0Oo.Rows.Fixed || oO0__0Oo.Rows.Count <= oO0__0Oo.Rows.Fixed)
				{
					goto IL_4AA;
				}
				IL_494:
				num2 = 58;
				oO0__0Oo.Row = oO0__0Oo.Rows.Fixed;
				IL_4AA:
				oO0__0Oo = null;
				IL_4AD:
				num2 = 60;
				if (OO_00oOO.MainTable == OO_00oOO.CurrentTable)
				{
					goto IL_519;
				}
				IL_4BC:
				num2 = 61;
				oO0__0Oo0 oO0__0Oo2 = OO_00oOO.CurrentTable.foxGrid;
				IL_4CB:
				num2 = 62;
				if (!(oO0__0Oo2.Row < oO0__0Oo2.Rows.Fixed & oO0__0Oo2.Rows.Count > oO0__0Oo2.Rows.Fixed))
				{
					goto IL_516;
				}
				IL_500:
				num2 = 63;
				oO0__0Oo2.Row = oO0__0Oo2.Rows.Fixed;
				IL_516:
				oO0__0Oo2 = null;
				IL_519:
				num2 = 65;
				this.OoOO_o00._.++;
				IL_52A:
				num2 = 66;
				if (this.OoOO_o00._. != 1)
				{
					goto IL_5A2;
				}
				IL_536:
				num2 = 67;
				if (!O00O0_oo_.Oo.O_.)
				{
					goto IL_987;
				}
				IL_543:
				num2 = 68;
				string a_ = "SystemIdle_" + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_562:
				num2 = 69;
				if (O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_, null, false, "", false))
				{
					goto IL_987;
				}
				IL_57E:
				num2 = 70;
				O00O0_oo_.Oo.O_. = false;
				IL_587:
				num2 = 71;
				MessageBox.Show("菜单的SystemIdle事件执行过程中发生错误，将暂停执行该事件，请及时修改事件代码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				goto IL_987;
				IL_5A2:
				num2 = 73;
				if (this.OoOO_o00._. != 2)
				{
					goto IL_5DE;
				}
				IL_5AE:
				num2 = 74;
				if (!this.oOo0_.0__ooo.)
				{
					goto IL_987;
				}
				IL_5BC:
				num2 = 75;
				this.oOo0_.0__ooo. = false;
				IL_5C6:
				num2 = 76;
				OO_00oOO.Functions.oOoo0oOOo_._Oo.(false, "");
				goto IL_987;
				IL_5DE:
				num2 = 78;
				if (this.OoOO_o00._. != 3)
				{
					goto IL_719;
				}
				IL_5ED:
				num2 = 79;
				IEnumerator<Foxtable.Table> enumerator4 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					Foxtable.Table table = enumerator4.Current;
					IL_60A:
					num2 = 80;
					if (table.TableType == TableTypeEnum.Normal && !table.IsRelation && table.foxGrid.FindForm() == null)
					{
						IL_636:
						num2 = 82;
						if (this.oO00_.O.().TabPages[table.Name] != null)
						{
							IL_655:
							num2 = 83;
							int num3 = 0;
							IL_65B:
							num2 = 84;
							IEnumerator enumerator5 = ((ooOOoOoOo_O)this.oO00_.O.().TabPages[table.Name]).O.o0ooo_0_oo_.().TabPages[0].Controls.GetEnumerator();
							while (enumerator5.MoveNext())
							{
								object obj = enumerator5.Current;
								System.Windows.Forms.Control control2 = (System.Windows.Forms.Control)obj;
								IL_6A6:
								num2 = 85;
								if (control2 is FormPanel)
								{
									IL_6B2:
									num2 = 86;
									num3 = 1;
									break;
								}
								IL_6BA:
								num2 = 88;
							}
							IL_6C6:
							num2 = 89;
							if (enumerator5 is IDisposable)
							{
								(enumerator5 as IDisposable).Dispose();
							}
							IL_6DE:
							num2 = 90;
							if (num3 == 0)
							{
								IL_6E5:
								num2 = 91;
								O_0_OoOoO.o0O0Oo_O.oOO0.(table.foxGrid);
							}
						}
					}
					IL_6F4:
					num2 = 92;
				}
				IL_703:
				num2 = 93;
				if (enumerator4 != null)
				{
					enumerator4.Dispose();
					goto IL_987;
				}
				goto IL_987;
				IL_719:
				num2 = 95;
				if (this.OoOO_o00._. != 4)
				{
					goto IL_81A;
				}
				IL_728:
				num2 = 96;
				if (!this.OOOO_OOO.oO_o_.)
				{
					goto IL_788;
				}
				IL_733:
				num2 = 97;
				this.OOOO_OOO.oO_o_. = false;
				IL_73D:
				num2 = 98;
				string path = OO_00oOO.ProjectPath + "Bin\\" + OooOOo.ooo_O.0.("") + ".Project.dll";
				IL_760:
				num2 = 99;
				byte[] rawAssembly = File.ReadAllBytes(path);
				IL_76C:
				num2 = 100;
				O00O0_oo_.O___.O_0OoO. = Assembly.Load(rawAssembly);
				IL_77B:
				num2 = 101;
				O00O0_oo_.O__o00o0.Ooo..Oo.0oOoO.();
				IL_788:
				num2 = 102;
				if (!OO_00oOO.Forms.Oo._O_.)
				{
					goto IL_987;
				}
				IL_79A:
				num2 = 103;
				OO_00oOO.Forms.Oo._O_. = false;
				IL_7A8:
				num2 = 104;
				IEnumerator<Foxtable.WinForm.Form> enumerator6 = OO_00oOO.Forms.GetEnumerator();
				while (enumerator6.MoveNext())
				{
					Foxtable.WinForm.Form form2 = enumerator6.Current;
					IL_7C2:
					num2 = 105;
					if (form2.Opened)
					{
						IL_7CE:
						num2 = 106;
						O_0OOo0o0 o_0OOo0o = new O_0OOo0o0();
						IL_7D8:
						num2 = 107;
						form2.Panel.Controls.Add(o_0OOo0o);
						IL_7EE:
						num2 = 108;
						o_0OOo0o.BringToFront();
					}
					IL_7F8:
					num2 = 109;
				}
				IL_804:
				num2 = 110;
				if (enumerator6 != null)
				{
					enumerator6.Dispose();
					goto IL_987;
				}
				goto IL_987;
				IL_81A:
				num2 = 112;
				if (this.OoOO_o00._. != 5)
				{
					goto IL_876;
				}
				IL_826:
				num2 = 113;
				if (!O00O0_oo_.O00oO_.0.)
				{
					goto IL_987;
				}
				IL_833:
				num2 = 114;
				if (O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "SystemIdle", null, false, "", false))
				{
					goto IL_987;
				}
				IL_852:
				num2 = 115;
				O00O0_oo_.O00oO_.0. = false;
				IL_85B:
				num2 = 116;
				MessageBox.Show("项目的SystemIdle事件执行过程中发生错误，将暂停执行该事件，请及时修改事件代码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				goto IL_987;
				IL_876:
				num2 = 118;
				if (this.OoOO_o00._. != 6)
				{
					goto IL_8D5;
				}
				IL_882:
				num2 = 119;
				IEnumerator<DataTable> enumerator7 = OO_00oOO.DataTables.GetEnumerator();
				while (enumerator7.MoveNext())
				{
					DataTable dataTable2 = enumerator7.Current;
					IL_89C:
					num2 = 120;
					if (dataTable2.oOoo.oO__.)
					{
						IL_8A8:
						num2 = 121;
						dataTable2.o0o0.o.(false);
					}
					IL_8B3:
					num2 = 122;
				}
				IL_8BF:
				num2 = 123;
				if (enumerator7 != null)
				{
					enumerator7.Dispose();
					goto IL_987;
				}
				goto IL_987;
				IL_8D5:
				num2 = 125;
				if (this.OoOO_o00._. != 7)
				{
					goto IL_987;
				}
				IL_8E4:
				num2 = 126;
				this.o._O0_00o0_O.++;
				IL_8F5:
				num2 = 127;
				if (this.o._O0_00o0_O. != 100)
				{
					goto IL_934;
				}
				IL_902:
				num2 = 128;
				this.o._O0_00o0_O. = 0;
				IL_90F:
				num2 = 129;
				if (o_0_oOO__.Oo._OOO.())
				{
					goto IL_934;
				}
				IL_91C:
				num2 = 130;
				if (O00O0_oo_.oO_oOoOO0o.O.)
				{
					goto IL_934;
				}
				IL_929:
				num2 = 131;
				O0_0_O__.o_0O_0oo.oo0.();
				IL_934:
				num2 = 132;
				this.OoOO_o00._. = 0;
				IL_941:
				num2 = 133;
				if ((DateTime.Now - this.O.o_O_oo__0.).TotalMinutes <= 5.0)
				{
					goto IL_987;
				}
				IL_96B:
				num2 = 134;
				this.O.o_O_oo__0. = DateTime.Now;
				IL_97C:
				num2 = 135;
				O00O0_oo_.Ooo_Oo.O0ooO.();
				IL_987:
				num2 = 136;
				if (!(base.ActiveControl is C1DockingTabPage))
				{
					goto IL_A0B;
				}
				IL_99A:
				num2 = 137;
				C1DockingTabPage c1DockingTabPage = (C1DockingTabPage)base.ActiveControl;
				IL_9AD:
				num2 = 138;
				if (c1DockingTabPage.Controls.Count <= 0 || !c1DockingTabPage.Controls[0].CanFocus)
				{
					goto IL_A08;
				}
				IL_9D6:
				num2 = 139;
				if (c1DockingTabPage.Controls[0] is O0_0_oO0)
				{
					goto IL_A08;
				}
				IL_9F0:
				num2 = 140;
				c1DockingTabPage.Controls[0].Select();
				IL_A08:
				c1DockingTabPage = null;
				IL_A0B:
				num2 = 142;
				if (!(base.ActiveControl is C1DockingTab))
				{
					goto IL_A6F;
				}
				IL_A1E:
				num2 = 143;
				C1DockingTab c1DockingTab = (C1DockingTab)base.ActiveControl;
				IL_A31:
				num2 = 144;
				if (c1DockingTab.SelectedTab == null)
				{
					goto IL_A6C;
				}
				IL_A40:
				num2 = 145;
				if (c1DockingTab.SelectedTab.Controls.Count <= 0)
				{
					goto IL_A6C;
				}
				IL_A5A:
				num2 = 146;
				c1DockingTab.SelectedTab.Select();
				IL_A6C:
				c1DockingTab = null;
				IL_A6F:
				num2 = 148;
				if (System.Windows.Forms.Control.ModifierKeys != Keys.None)
				{
					goto IL_A95;
				}
				IL_A7C:
				num2 = 149;
				if (!O00O0_oo_.ooo0.o.)
				{
					goto IL_A95;
				}
				IL_A89:
				num2 = 150;
				O00O0_oo_.ooo0.o. = false;
				IL_A95:
				goto IL_D43;
				IL_A9A:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_D04:
				goto IL_D38;
				IL_D06:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_D16:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_D06;
			}
			IL_D38:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_D43:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003784 RID: 14212 RVA: 0x00189B70 File Offset: 0x00187D70
		private void <<EMPTY_NAME>>()
		{
			if (OO_00oOO.MainTable != null)
			{
				string a_ = "MainTableChanged_" + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_, null, false, this.OOo0.o., false);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "MainTableChanged", null, false, "项目", false);
			}
		}

		// Token: 0x06003785 RID: 14213 RVA: 0x00189BCC File Offset: 0x00187DCC
		private void <<EMPTY_NAME>>()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				string a_ = "CurrentTableChanged_" + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_, null, false, this.OOo0.o., false);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "CurrentTableChanged", null, false, "项目", false);
			}
		}

		// Token: 0x06003786 RID: 14214 RVA: 0x00189C28 File Offset: 0x00187E28
		private void <<EMPTY_NAME>>(object A_0, C1TopicBarClickEventArgs A_1)
		{
			if (A_1.Link.Tag != null)
			{
				string left = A_1.Link.Tag.ToString();
				if (Operators.CompareString(left, "Home", true) == 0)
				{
					new Process
					{
						File = "http://www.foxtable.com"
					}.Start();
					return;
				}
				if (Operators.CompareString(left, "BBS", true) == 0)
				{
					new Process
					{
						File = "http://www.foxtable.com/bbs/"
					}.Start();
					return;
				}
				if (Operators.CompareString(left, "Feedback", true) == 0)
				{
					Process.Start("mailto:foxtable@qq.com");
					return;
				}
				if (Operators.CompareString(left, "Order", true) == 0)
				{
					new Process
					{
						File = "http://www.foxtable.com/contact.html"
					}.Start();
					return;
				}
				if (Operators.CompareString(left, "New", true) == 0)
				{
					Project.Create();
					return;
				}
				if (Operators.CompareString(left, "Open", true) == 0)
				{
					Project.Open();
					return;
				}
				if (Operators.CompareString(left, "Help", true) == 0)
				{
					OO_00oOO.ShowHelpWindow();
					return;
				}
				if (Operators.CompareString(left, "RecenFile", true) == 0)
				{
					if (OO_00oOO.FileSys.FileExists(A_1.Link.ToolTipText))
					{
						A_1.Link.TopicBar.Enabled = false;
						Project.Open(A_1.Link.ToolTipText, new string[0]);
						return;
					}
					MessageBox.Show("文件不存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				else if (Operators.CompareString(left, "Demo", true) == 0)
				{
					string text = O00O0_oo_.Ooo_Oo.O0ooO.() + "CaseStudy\\基本功能演示" + o0oO0O0_0__.O_oOoOoo._O.();
					if (OO_00oOO.FileSys.FileExists(text))
					{
						A_1.Link.TopicBar.Enabled = false;
						Project.Open(text, new string[0]);
						return;
					}
				}
				else if (Operators.CompareString(left, "presentation", true) == 0)
				{
					string text2 = O00O0_oo_.Ooo_Oo.O0ooO.() + "CaseStudy\\基本功能介绍" + o0oO0O0_0__.O_oOoOoo._O.();
					if (OO_00oOO.FileSys.FileExists(text2))
					{
						A_1.Link.TopicBar.Enabled = false;
						Project.Open(text2, new string[0]);
					}
				}
			}
		}

		// Token: 0x06003787 RID: 14215 RVA: 0x00189E18 File Offset: 0x00188018
		private void <<EMPTY_NAME>>(object A_0, TabPageEventArgs A_1)
		{
			try
			{
				A_1.TabPage.Controls.Clear();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06003788 RID: 14216 RVA: 0x00189E58 File Offset: 0x00188058
		private void <<EMPTY_NAME>>(object A_0, TabPageCancelEventArgs A_1)
		{
			C1DockingTabPage tabPage = A_1.TabPage;
			if (tabPage != null)
			{
				System.Windows.Forms.Control control = O0_0_O__.oO.0oO_0O.(tabPage.Controls);
				if (control != null && control.DataBindings.Count > 0)
				{
					control.DataBindings[0].WriteValue();
				}
			}
			if (tabPage.Controls.Count == 1)
			{
				System.Windows.Forms.Control control2 = tabPage.Controls[0];
				if (control2 is FormPanel)
				{
					Foxtable.WinForm.Form form = OO_00oOO.Forms[control2.Name];
					FormEventArgs formEventArgs = new FormEventArgs(OO_00oOO.Forms[control2.Name]);
					string a_ = "BeforeClose_" + Conversions.ToString(form.oOOo0OOO_o_.O0.["Key"]);
					O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.Forms[control2.Name].O0_o_O.oOo., a_, new object[]
					{
						formEventArgs
					}, false, form.Name, false);
					if (form.o_oOOo0.O.)
					{
						A_1.Cancel = formEventArgs.Cancel;
					}
					if (!A_1.Cancel)
					{
						form.ooO.0__.();
						form.OO0O.O0__o.();
					}
				}
			}
		}

		// Token: 0x06003789 RID: 14217 RVA: 0x00189F6C File Offset: 0x0018816C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num2;
			int num5;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				if (!OO_00oOO.SystemReady)
				{
					goto IL_1B8;
				}
				IL_0C:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_13:
				num = 4;
				if (this.oooO__OOoO.0. != 1)
				{
					goto IL_10A;
				}
				IL_21:
				num = 5;
				if (this.oO_oO0O__.o0_o.)
				{
					goto IL_1A7;
				}
				IL_2E:
				num = 6;
				this.oO_oO0O__.o0_o. = true;
				IL_37:
				num = 7;
				object objectValue = RuntimeHelpers.GetObjectValue(OO_00oOO.Registry.GetValue("HKEY_CURRENT_USER\\Software\\Foxtable", "LastUpdate", ""));
				IL_58:
				num = 8;
				string s = "";
				IL_61:
				num = 9;
				if (objectValue == null)
				{
					goto IL_72;
				}
				IL_67:
				num = 10;
				s = objectValue.ToString();
				IL_72:
				num = 11;
				DateTime today;
				if (DateTime.TryParse(s, out today))
				{
					goto IL_B0;
				}
				IL_80:
				num = 12;
				today = DateTime.Today;
				IL_8A:
				num = 13;
				OO_00oOO.Registry.SetValue("HKEY_CURRENT_USER\\Software\\Foxtable", "LastUpdate", DateTime.Today);
				goto IL_1A7;
				IL_B0:
				num = 15;
				if ((DateTime.Today - today).TotalDays <= 90.0)
				{
					goto IL_1A7;
				}
				IL_D6:
				num = 16;
				if (!o_0_oOO__.o0.0oO0.(4))
				{
					goto IL_1A7;
				}
				IL_E4:
				num = 17;
				OO_00oOO.Registry.SetValue("HKEY_CURRENT_USER\\Software\\Foxtable", "LastUpdate", DateTime.Today);
				goto IL_1A7;
				IL_10A:
				num = 19;
				if (this.oooO__OOoO.0. != 2)
				{
					goto IL_16E;
				}
				IL_116:
				num = 20;
				int num3 = Foxtable.My.b.ooOO_.Oo0o00OO.().Count;
				IL_125:
				num = 21;
				if (num3 <= 60)
				{
					goto IL_137;
				}
				IL_12E:
				num = 22;
				O00O0_oo_.O0_.O_00.(true);
				IL_137:
				num = 23;
				if (!(num3 >= 90 & !this.O_00_ooO_o_.O.()))
				{
					goto IL_1A7;
				}
				IL_14F:
				num = 24;
				if (O00O0_oo_.oO_oOoOO0o.O.)
				{
					goto IL_1A7;
				}
				IL_159:
				num = 25;
				Main.O0.oOO00..oOo_Oo.0Oooo.().Enabled = false;
				goto IL_1A7;
				IL_16E:
				num = 27;
				if (this.oooO__OOoO.0. != 4)
				{
					goto IL_1A7;
				}
				IL_17A:
				num = 28;
				if (o_0_oOO__.oo_.o.())
				{
					goto IL_198;
				}
				IL_184:
				num = 29;
				if (O00O0_oo_.oO_oOoOO0o.O.)
				{
					goto IL_198;
				}
				IL_18E:
				num = 30;
				base.Enabled = false;
				IL_198:
				num = 31;
				this.o0_O._oO00_0O.().Enabled = false;
				IL_1A7:
				num = 32;
				this.oooO__OOoO.0.++;
				IL_1B8:
				goto IL_28E;
				IL_1BD:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_24F:
				goto IL_283;
				IL_251:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_261:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_251;
			}
			IL_283:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_28E:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600378A RID: 14218 RVA: 0x0018A22C File Offset: 0x0018842C
		private bool <<EMPTY_NAME>>()
		{
			int num;
			bool result;
			int num7;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (!SystemInformation.TerminalServerSession)
				{
					goto IL_22;
				}
				IL_10:
				num2 = 3;
				this.O.o_O_oo__0. = true;
				IL_19:
				num2 = 4;
				result = true;
				goto IL_12D;
				IL_22:
				num2 = 5;
				string text = O_0_O_00_.oO0o._oo0oO.();
				IL_2B:
				num2 = 6;
				this.O.o_O_oo__0. = true;
				IL_34:
				num2 = 7;
				if (Operators.CompareString(text, "", true) != 0)
				{
					goto IL_4E;
				}
				IL_45:
				num2 = 8;
				result = false;
				goto IL_12D;
				IL_4E:
				num2 = 9;
				string text2 = O_0_O_00_.OO00o0O.O0.().Substring(4, 4);
				IL_5F:
				num2 = 10;
				string s = text.Substring(4, 4);
				IL_6D:
				num2 = 11;
				string text3 = "";
				IL_77:
				num2 = 12;
				text2 = Foxtable.WinForm.Form.o0o.00OO.("EUNumber(" + text2 + ")").ToString();
				IL_97:
				num2 = 13;
				text2 = o__Oo__OOO0_.EncryptText(text2, "fox", "table");
				IL_AD:
				num2 = 14;
				text2 = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., text2);
				IL_BE:
				num2 = 15;
				text2 = O_0_O_00_.oO0o._oo0oO.(text2);
				IL_CA:
				num2 = 16;
				int num3 = 0;
				do
				{
					IL_D0:
					num2 = 17;
					text3 += Conversions.ToString((int)((text2[num3] + '\u0001') % '\t' + '\u0001'));
					IL_F1:
					num2 = 18;
					num3++;
				}
				while (num3 <= 3);
				IL_FF:
				num2 = 19;
				int num4;
				int.TryParse(text3, out num4);
				IL_10C:
				num2 = 20;
				int num5;
				int.TryParse(s, out num5);
				IL_119:
				num2 = 21;
				this.O.o_O_oo__0. = true;
				IL_123:
				num2 = 22;
				result = (num4 == num5);
				IL_12D:
				goto IL_1DB;
				IL_132:
				int num6 = num7 + 1;
				num7 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num6);
				IL_19C:
				goto IL_1D0;
				IL_19E:
				num7 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1AE:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num7 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_19E;
			}
			IL_1D0:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1DB:
			if (num7 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x0600378B RID: 14219 RVA: 0x0018A43C File Offset: 0x0018863C
		private void <<EMPTY_NAME>>(object A_0, TabPageCancelEventArgs A_1)
		{
			A_1.Cancel = true;
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeCloseTable", null, false, "项目", false);
		}

		// Token: 0x0600378C RID: 14220 RVA: 0x0018A460 File Offset: 0x00188660
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (OO_00oOO.Tables != null)
			{
				try
				{
					foreach (Foxtable.Table table in OO_00oOO.Tables)
					{
						if (table.Grid.FindForm() != null && table.Grid.RowSel >= table.Grid.Rows.Fixed && (table.Grid.RowSel < table.Grid.TopRow || table.Grid.RowSel > table.Grid.BottomRow))
						{
							table.Grid.TopRow = table.Grid.RowSel;
						}
					}
				}
				finally
				{
					IEnumerator<Foxtable.Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x0600378D RID: 14221 RVA: 0x0018A520 File Offset: 0x00188720
		private void <<EMPTY_NAME>>(object A_0, FileSystemEventArgs A_1)
		{
			string right;
			try
			{
				foreach (DataTable dataTable in OO_00oOO.DataTables)
				{
					if (dataTable.o0.000.)
					{
						return;
					}
					right = string.Concat(new string[]
					{
						OO_00oOO.ProjectPath,
						"Bin\\",
						OooOOo.ooo_O.0.(""),
						".DataTable.",
						OooOOo.o_o_.O_.(dataTable.Name),
						".dll"
					});
					if (Operators.CompareString(A_1.FullPath, right, true) == 0)
					{
						dataTable.oOoo.oO__. = true;
					}
				}
			}
			finally
			{
				IEnumerator<DataTable> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			right = OO_00oOO.ProjectPath + "Bin\\" + OooOOo.ooo_O.0.("") + ".Project.dll";
			if (Operators.CompareString(A_1.FullPath, right, true) == 0 && !Ooo_.o.00.)
			{
				this.OOOO_OOO.oO_o_. = true;
			}
			right = OO_00oOO.ProjectPath + "Bin\\" + OooOOo.ooo_O.0.("") + ".Function.dll";
			if (Operators.CompareString(A_1.FullPath, right, true) == 0 && !Ooo_.OOO.___.)
			{
				this.oOo0_.0__ooo. = true;
			}
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x0018A648 File Offset: 0x00188848
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!this.o_.oo_0o00O_. && OO_00oOO.SystemReady)
			{
				this.o_.oo_0o00O_. = true;
				this.O00._O.().Enabled = false;
				this.O.0o_Oo0__.();
				o0000O___0.o_0o_.0ooooo.();
				this.o_.oo_0o00O_. = false;
				this.O00._O.().Enabled = true;
			}
		}

		// Token: 0x0600378F RID: 14223 RVA: 0x0018A698 File Offset: 0x00188898
		private void <<EMPTY_NAME>>()
		{
			RequestEventArgs requestEventArgs = null;
			int num = 0;
			object o_O_00O_.oO_. = OO_00oOO.HttpServer.o_O_00O_.oO_.;
			lock (o_O_00O_.oO_.)
			{
				while (OO_00oOO.HttpServer.o_O_00O_.oO_..Count > 0 && OO_00oOO.HttpServer.o_O_00O_.oO_..Count < 10)
				{
					requestEventArgs = OO_00oOO.HttpServer.o_O_00O_.oO_..Dequeue();
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeHttpRequest", new object[]
					{
						requestEventArgs
					}, true, "项目", false);
					if (requestEventArgs.Cancel || requestEventArgs.ooO0o._o_.)
					{
						OO_00oOO.HttpServer.OO._0O..Enqueue(requestEventArgs);
						num++;
						if (num >= 5)
						{
							break;
						}
					}
					else
					{
						OO_00oOO.HttpServer.o_O_00O_.oO_..Add(requestEventArgs);
						new Thread(new ThreadStart(requestEventArgs.Oo0O.OoO_oOOo.)).Start();
					}
				}
				requestEventArgs = null;
				if (OO_00oOO.HttpServer.OO._0O..Count > 0)
				{
					requestEventArgs = OO_00oOO.HttpServer.OO._0O..Dequeue();
				}
			}
			if (this.o_oooo.0o0O_OO. == 0)
			{
				if (o_0_oOO__.o0.0oO0.())
				{
					this.o_oooo.0o0O_OO. = 1;
				}
				else
				{
					this.o_oooo.0o0O_OO. = 2;
				}
			}
			if (requestEventArgs == null)
			{
				if (O00O0_oo_.oo___O0OO.0.().Count > 0 && this.o_oooo.0o0O_OO. == 2)
				{
					O00O0_oo_.oo___O0OO.0.().Clear();
					return;
				}
			}
			else
			{
				if (this.o_oooo.0o0O_OO. == 1 && !requestEventArgs.Cancel && !requestEventArgs.ooO0o._o_.)
				{
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "HttpRequest", new object[]
					{
						requestEventArgs
					}, true, "项目", false);
				}
				if (!requestEventArgs.AsyncExecute)
				{
					requestEventArgs.ooO0o._o_..Clear();
					requestEventArgs.O__OOOO_.OooO..Clear();
					try
					{
						foreach (string text in requestEventArgs.O__OOOO_.OooO..Keys)
						{
						}
					}
					finally
					{
						Dictionary<string, string>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					requestEventArgs.O__OOOO_.OooO..Clear();
					try
					{
						requestEventArgs.Request.InputStream.Close();
						if (!requestEventArgs.ooO0o._o_.)
						{
							if (!requestEventArgs.O_O0o.Oo0__oO.)
							{
								requestEventArgs.StatusCode = 404;
								requestEventArgs.StatusDescription = "foxtable web server has started(error 404)";
								new Oo_o0OOO_0O_("foxtable web server has started(error 404).", requestEventArgs.Response, "utf-8").oO0o0_oo.O0oo0.(null);
							}
							else
							{
								requestEventArgs.Response.OutputStream.Close();
								requestEventArgs.Response.Close();
								requestEventArgs.Response.Abort();
							}
						}
					}
					catch (Exception ex)
					{
					}
				}
			}
		}

		// Token: 0x06003790 RID: 14224 RVA: 0x0018A938 File Offset: 0x00188B38
		public void <<EMPTY_NAME>>(string A_0, params object[] A_1)
		{
			checked
			{
				if (!base.Disposing && !base.IsDisposed)
				{
					for (int i = 0; i < A_1.Length; i++)
					{
						object objectValue = RuntimeHelpers.GetObjectValue(A_1[i]);
						if (objectValue != null)
						{
							if (objectValue is C1FlexGrid)
							{
								C1FlexGrid c1FlexGrid = (C1FlexGrid)objectValue;
								Font font = c1FlexGrid.Font;
								this.oO00_.O.().SetTheme(RuntimeHelpers.GetObjectValue(objectValue), A_0);
								c1FlexGrid.Font = font;
							}
							else if (C1ThemeController.IsObjectThemeable(RuntimeHelpers.GetObjectValue(objectValue)))
							{
								this.oO00_.O.().SetTheme(RuntimeHelpers.GetObjectValue(objectValue), A_0);
								if (objectValue is C1DockingTab)
								{
									((C1DockingTab)objectValue).TabSizeMode = TabSizeModeEnum.Normal;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06003791 RID: 14225 RVA: 0x0018A9D6 File Offset: 0x00188BD6
		internal void <<EMPTY_NAME>>(params object[] A_0)
		{
			this.O_00_ooO_o_.O.("(default)", A_0);
		}

		// Token: 0x06003792 RID: 14226 RVA: 0x0018A9E4 File Offset: 0x00188BE4
		internal void <<EMPTY_NAME>>(params object[] A_0)
		{
			checked
			{
				if (!base.Disposing && !base.IsDisposed)
				{
					for (int i = 0; i < A_0.Length; i++)
					{
						object objectValue = RuntimeHelpers.GetObjectValue(A_0[i]);
						if (C1ThemeController.IsObjectThemeable(RuntimeHelpers.GetObjectValue(objectValue)) && !(objectValue is o00))
						{
							this.oO00_.O.().SetTheme(RuntimeHelpers.GetObjectValue(objectValue), null);
						}
					}
				}
			}
		}

		// Token: 0x06003793 RID: 14227 RVA: 0x0018AA41 File Offset: 0x00188C41
		internal string <<EMPTY_NAME>>(object A_0)
		{
			return this.oO00_.O.().GetTheme(RuntimeHelpers.GetObjectValue(A_0));
		}

		// Token: 0x06003794 RID: 14228 RVA: 0x0018AA54 File Offset: 0x00188C54
		internal string <<EMPTY_NAME>>()
		{
			return this.oO00_.O.().Theme;
		}

		// Token: 0x06003795 RID: 14229 RVA: 0x0018AA64 File Offset: 0x00188C64
		internal void <<EMPTY_NAME>>(string A_0)
		{
			int num2;
			int num4;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				if (Operators.CompareString(A_0, "(default)", true) != 0)
				{
					goto IL_19;
				}
				IL_10:
				num = 2;
				A_0 = O00O0_oo_.O00._.;
				IL_19:
				num = 3;
				if (Operators.CompareString(this.oO00_.O.().Theme, A_0, true) == 0)
				{
					goto IL_44;
				}
				IL_2F:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_36:
				num = 5;
				this.oO00_.O.().Theme = A_0;
				IL_44:
				goto IL_AB;
				IL_46:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_6C:
				goto IL_A0;
				IL_6E:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_7E:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_6E;
			}
			IL_A0:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_AB:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003796 RID: 14230 RVA: 0x0018AB34 File Offset: 0x00188D34
		internal string <<EMPTY_NAME>>()
		{
			string result;
			if (Operators.CompareString(this.O.ooooO., "(default)", true) == 0)
			{
				result = O00O0_oo_.o0__.OO0_0.;
			}
			else
			{
				result = this.O.ooooO.;
			}
			return result;
		}

		// Token: 0x06003797 RID: 14231 RVA: 0x0018AB64 File Offset: 0x00188D64
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.O.ooooO. = A_0;
			if (Operators.CompareString(A_0, "(default)", true) == 0)
			{
				A_0 = O00O0_oo_.o0__.OO0_0.;
			}
			if (Operators.CompareString(this.o0_O._oO00_0O.(this.oOo_Oo.0Oooo.()), A_0, true) != 0)
			{
				C1Theme themeByName = C1ThemeController.GetThemeByName(A_0, false);
				if (Operators.CompareString(A_0, "", true) > 0 && Operators.CompareString(A_0, "Office2013Green", true) != 0 && !A_0.StartsWith("Foxtable", StringComparison.OrdinalIgnoreCase))
				{
					themeByName.Children["C1Ribbon"].Children["Groups"].Children["Font"].AssignFrom(this.o.0_OO0OO.);
				}
				string left = A_0;
				if (Operators.CompareString(left, "Windows8Red", true) == 0 || Operators.CompareString(left, "Windows8Green", true) == 0 || Operators.CompareString(left, "Windows8Gray", true) == 0 || Operators.CompareString(left, "Windows8Brown", true) == 0 || Operators.CompareString(left, "Windows8Blue", true) == 0 || Operators.CompareString(left, "Office2016White", true) == 0 || Operators.CompareString(left, "Office2013Red", true) == 0 || Operators.CompareString(left, "Office2013Green", true) == 0 || Operators.CompareString(left, "Office2013LightGray", true) == 0 || Operators.CompareString(left, "Office2013Gray", true) == 0 || Operators.CompareString(left, "Office2013White", true) == 0 || Operators.CompareString(left, "Office2013DarkGray", true) == 0 || Operators.CompareString(left, "Office2016DarkGray", true) == 0 || Operators.CompareString(left, "Office2016Colorful", true) == 0 || Operators.CompareString(left, "MacBlue", true) == 0 || Operators.CompareString(left, "MacSilver", true) == 0 || Operators.CompareString(left, "MaterialDark", true) == 0 || Operators.CompareString(left, "Office2010Barbie", true) == 0 || Operators.CompareString(left, "VS2013Dark", true) == 0 || Operators.CompareString(left, "Office2010Red", true) == 0 || Operators.CompareString(left, "Office2010Green", true) == 0)
				{
					ThemeItem source = themeByName.Children["C1Ribbon"].Children["AppButton"].Children["Default"].Children["Background"];
					ThemeItem source2 = themeByName.Children["C1Ribbon"].Children["AppButton"].Children["Default"].Children["TextColor"];
					ThemeItem themeItem = themeByName.Children["C1Command"].Children["C1DockingTab"].Children["Tabs"].Children["Selected"];
					themeItem.Children["Background"].AssignFrom(source);
					themeItem.Children["BorderColor"].AssignFrom(source);
					themeItem.Children["BorderColor2"].AssignFrom(source);
					themeItem.Children["ForeColor"].AssignFrom(source2);
					source = themeByName.Children["C1Ribbon"].Children["AppButton"].Children["Hot"].Children["Background"];
					source2 = themeByName.Children["C1Ribbon"].Children["AppButton"].Children["Hot"].Children["TextColor"];
					ThemeItem themeItem2 = themeByName.Children["C1Command"].Children["C1DockingTab"].Children["Tabs"].Children["Hot"];
					themeItem2.Children["Background"].AssignFrom(source);
					themeItem2.Children["BorderColor"].AssignFrom(source);
					themeItem2.Children["BorderColor2"].AssignFrom(source);
					themeItem2.Children["ForeColor"].AssignFrom(source2);
					ThemeItem themeItem3 = themeByName.Children["C1Command"].Children["C1DockingTab"].Children["Tabs"];
					themeItem3.Children["SelectedHot"].AssignFrom(themeItem3.Children["Hot"]);
					themeItem3.Children["Pressed"].AssignFrom(themeItem3.Children["Selected"]);
				}
				foreach (System.Windows.Forms.Control control in new System.Windows.Forms.Control[]
				{
					this,
					this.oOo_Oo.0Oooo.(),
					this.oO00_.O.(),
					this.oO00_.O.(),
					this.OOOO_O00.__0.(),
					this.oO_0.O00O_.(),
					this.o0_O._oO00_0O.(),
					this.O0Ooo.Oo.()
				})
				{
					if (control != null)
					{
						this.O.O_____00.(new object[]
						{
							control
						});
						themeByName.ApplyThemeToObject(control);
						if (Operators.CompareString(A_0, "System", true) == 0 && control is C1DockingTab)
						{
							((C1DockingTab)control).BorderStyle = BorderStyle.Fixed3D;
						}
						if (control == this.oO00_.O.())
						{
							try
							{
								foreach (object obj in this.oO00_.O.().TabPages)
								{
									ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
									this.O.O_____00.(new object[]
									{
										ooOOoOoOo_O.O.o0ooo_0_oo_.()
									});
									themeByName.ApplyThemeToObject(ooOOoOoOo_O.O.o0ooo_0_oo_.());
								}
							}
							finally
							{
								IEnumerator enumerator;
								if (enumerator is IDisposable)
								{
									(enumerator as IDisposable).Dispose();
								}
							}
						}
					}
				}
				if (A_0.StartsWith("Foxtable", StringComparison.OrdinalIgnoreCase))
				{
					this.oO00_.O.().TabAreaSpacing = 0;
				}
				else
				{
					this.oO00_.O.().TabAreaSpacing = 2;
				}
				this.oO00_.O.().TabSizeMode = TabSizeModeEnum.Normal;
			}
		}

		// Token: 0x06003798 RID: 14232 RVA: 0x0018B16C File Offset: 0x0018936C
		public void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0, string A_1 = "(default)")
		{
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is C1FlexGrid)
					{
						this.O_00_ooO_o_.O.(O00O0_oo_.O__o00o0.Ooo..GridThemeName, new object[]
						{
							control
						});
					}
					else
					{
						if (control is PropertyGrid || control is System.Windows.Forms.Label)
						{
							continue;
						}
						if (!(control is System.Windows.Forms.GroupBox) && !(control is System.Windows.Forms.SplitContainer) && !(control is System.Windows.Forms.Panel) && !(control is SplitterPanel) && !(control is O00o_o))
						{
							this.O_00_ooO_o_.O.(A_1, new object[]
							{
								control
							});
						}
					}
					if (control.Controls.Count > 0)
					{
						this.O_00_ooO_o_.O.(control.Controls, A_1);
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x06003799 RID: 14233 RVA: 0x0018B24C File Offset: 0x0018944C
		public void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0)
		{
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is oO0__0Oo0)
					{
						oO0__0Oo0 oO0__0Oo = (oO0__0Oo0)control;
						if (oO0__0Oo.o.OoO00OOo0O0o..TableType != TableTypeEnum.Normal || oO0__0Oo.o.OoO00OOo0O0o..IsCopy)
						{
							this.O.O_____00.(new object[]
							{
								control
							});
						}
					}
					else
					{
						if (C1ThemeController.IsObjectThemeable(control))
						{
							this.O.O_____00.(new object[]
							{
								control
							});
						}
						if (control.Controls.Count > 0)
						{
							this.O.O_____00.(control.Controls);
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x04001675 RID: 5749
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001676 RID: 5750
		[CompilerGenerated]
		private C1Ribbon <<EMPTY_NAME>>;

		// Token: 0x04001677 RID: 5751
		[CompilerGenerated]
		private RibbonApplicationMenu <<EMPTY_NAME>>;

		// Token: 0x04001678 RID: 5752
		[CompilerGenerated]
		private RibbonConfigToolBar <<EMPTY_NAME>>;

		// Token: 0x04001679 RID: 5753
		[CompilerGenerated]
		private RibbonGroup <<EMPTY_NAME>>;

		// Token: 0x0400167A RID: 5754
		[CompilerGenerated]
		private C1StatusBar <<EMPTY_NAME>>;

		// Token: 0x0400167B RID: 5755
		[CompilerGenerated]
		private O_O_o_o_O_o <<EMPTY_NAME>>;

		// Token: 0x0400167C RID: 5756
		[CompilerGenerated]
		private C1CommandDock <<EMPTY_NAME>>;

		// Token: 0x0400167D RID: 5757
		[CompilerGenerated]
		private o_o___O___oO <<EMPTY_NAME>>;

		// Token: 0x0400167E RID: 5758
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400167F RID: 5759
		[CompilerGenerated]
		private Ooo0 <<EMPTY_NAME>>;

		// Token: 0x04001680 RID: 5760
		[CompilerGenerated]
		private C1CommandHolder <<EMPTY_NAME>>;

		// Token: 0x04001681 RID: 5761
		[CompilerGenerated]
		private ToolTip <<EMPTY_NAME>>;

		// Token: 0x04001682 RID: 5762
		[CompilerGenerated]
		private System.Windows.Forms.Timer <<EMPTY_NAME>>;

		// Token: 0x04001683 RID: 5763
		[CompilerGenerated]
		private RibbonBottomToolBar <<EMPTY_NAME>>;

		// Token: 0x04001684 RID: 5764
		[CompilerGenerated]
		private RibbonTopToolBar <<EMPTY_NAME>>;

		// Token: 0x04001685 RID: 5765
		[CompilerGenerated]
		private System.Windows.Forms.Timer <<EMPTY_NAME>>;

		// Token: 0x04001686 RID: 5766
		[CompilerGenerated]
		private RibbonQat <<EMPTY_NAME>>;

		// Token: 0x04001687 RID: 5767
		[CompilerGenerated]
		private RibbonTab <<EMPTY_NAME>>;

		// Token: 0x04001688 RID: 5768
		[CompilerGenerated]
		private ImageList <<EMPTY_NAME>>;

		// Token: 0x04001689 RID: 5769
		[CompilerGenerated]
		private C1ThemeController <<EMPTY_NAME>>;

		// Token: 0x0400168A RID: 5770
		[CompilerGenerated]
		private RibbonLabel <<EMPTY_NAME>>;

		// Token: 0x0400168B RID: 5771
		[CompilerGenerated]
		private RibbonProgressBar <<EMPTY_NAME>>;

		// Token: 0x0400168C RID: 5772
		[CompilerGenerated]
		private RibbonLabel <<EMPTY_NAME>>;

		// Token: 0x0400168D RID: 5773
		[CompilerGenerated]
		private RibbonLabel <<EMPTY_NAME>>;

		// Token: 0x0400168E RID: 5774
		internal System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x0400168F RID: 5775
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04001690 RID: 5776
		internal DataTable <<EMPTY_NAME>>;

		// Token: 0x04001691 RID: 5777
		internal int <<EMPTY_NAME>>;

		// Token: 0x04001692 RID: 5778
		internal BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001693 RID: 5779
		internal C1CommandDock <<EMPTY_NAME>>;

		// Token: 0x04001694 RID: 5780
		internal C1CommandDock <<EMPTY_NAME>>;

		// Token: 0x04001695 RID: 5781
		internal C1CommandDock <<EMPTY_NAME>>;

		// Token: 0x04001696 RID: 5782
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001697 RID: 5783
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001698 RID: 5784
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001699 RID: 5785
		internal DateTime <<EMPTY_NAME>>;

		// Token: 0x0400169A RID: 5786
		private int <<EMPTY_NAME>>;

		// Token: 0x0400169B RID: 5787
		private long <<EMPTY_NAME>>;

		// Token: 0x0400169C RID: 5788
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400169D RID: 5789
		internal ToolTip <<EMPTY_NAME>>;

		// Token: 0x0400169E RID: 5790
		[CompilerGenerated]
		private FileSystemWatcher <<EMPTY_NAME>>;

		// Token: 0x0400169F RID: 5791
		private bool <<EMPTY_NAME>>;

		// Token: 0x040016A0 RID: 5792
		private bool <<EMPTY_NAME>>;

		// Token: 0x040016A1 RID: 5793
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040016A2 RID: 5794
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040016A3 RID: 5795
		internal oOo_o_o00OOO <<EMPTY_NAME>>;

		// Token: 0x040016A4 RID: 5796
		private ThemeItem <<EMPTY_NAME>>;

		// Token: 0x040016A5 RID: 5797
		private bool <<EMPTY_NAME>>;

		// Token: 0x040016A6 RID: 5798
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040016A7 RID: 5799
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040016A8 RID: 5800
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040016A9 RID: 5801
		private bool <<EMPTY_NAME>>;

		// Token: 0x040016AA RID: 5802
		private string <<EMPTY_NAME>>;

		// Token: 0x040016AB RID: 5803
		private string <<EMPTY_NAME>>;

		// Token: 0x040016AC RID: 5804
		private bool <<EMPTY_NAME>>;

		// Token: 0x040016AD RID: 5805
		private string <<EMPTY_NAME>>;

		// Token: 0x040016AE RID: 5806
		private int <<EMPTY_NAME>>;

		// Token: 0x040016AF RID: 5807
		private int <<EMPTY_NAME>>;

		// Token: 0x040016B0 RID: 5808
		private int <<EMPTY_NAME>>;

		// Token: 0x040016B1 RID: 5809
		private StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x040016B2 RID: 5810
		private int <<EMPTY_NAME>>;

		// Token: 0x040016B3 RID: 5811
		private bool <<EMPTY_NAME>>;

		// Token: 0x040016B4 RID: 5812
		private int <<EMPTY_NAME>>;
	}
}
