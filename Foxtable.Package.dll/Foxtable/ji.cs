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
	// Token: 0x0200035B RID: 859
	[DesignerGenerated]
	internal partial class ji : C1RibbonForm
	{
		// Token: 0x060034E4 RID: 13540 RVA: 0x00160464 File Offset: 0x0015E664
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

		// Token: 0x060034E5 RID: 13541 RVA: 0x00160518 File Offset: 0x0015E718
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

		// Token: 0x060034E6 RID: 13542 RVA: 0x0016138C File Offset: 0x0015F58C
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

		// Token: 0x060034E7 RID: 13543 RVA: 0x001614E6 File Offset: 0x0015F6E6
		private void <<EMPTY_NAME>>(C1ThemeController A_0, ObjectThemeEventArgs A_1)
		{
			if (A_1.Object is C1Button && Operators.CompareString(A_1.ThemeName, "Foxtable经典蓝", true) == 0)
			{
				((C1Button)A_1.Object).VisualStyle = C1.Win.C1Input.VisualStyle.System;
			}
		}

		// Token: 0x060034E8 RID: 13544 RVA: 0x00161519 File Offset: 0x0015F719
		[CompilerGenerated]
		internal virtual C1Ribbon <<EMPTY_NAME>>()
		{
			return this.O0_0O0o00000._.;
		}

		// Token: 0x060034E9 RID: 13545 RVA: 0x00161524 File Offset: 0x0015F724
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

		// Token: 0x060034EA RID: 13546 RVA: 0x00161567 File Offset: 0x0015F767
		[CompilerGenerated]
		internal virtual RibbonApplicationMenu <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x060034EB RID: 13547 RVA: 0x0016156F File Offset: 0x0015F76F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonApplicationMenu A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x060034EC RID: 13548 RVA: 0x00161578 File Offset: 0x0015F778
		[CompilerGenerated]
		internal virtual RibbonConfigToolBar <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x060034ED RID: 13549 RVA: 0x00161580 File Offset: 0x0015F780
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonConfigToolBar A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x060034EE RID: 13550 RVA: 0x00161589 File Offset: 0x0015F789
		[CompilerGenerated]
		internal virtual RibbonGroup <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x00161591 File Offset: 0x0015F791
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonGroup A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x0016159A File Offset: 0x0015F79A
		[CompilerGenerated]
		public virtual C1StatusBar <<EMPTY_NAME>>()
		{
			return this.OooOo0_._O.;
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x001615A2 File Offset: 0x0015F7A2
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1StatusBar A_0)
		{
			this.OooOo0_._O. = A_0;
		}

		// Token: 0x060034F2 RID: 13554 RVA: 0x001615AB File Offset: 0x0015F7AB
		[CompilerGenerated]
		internal virtual O_O_o_o_O_o <<EMPTY_NAME>>()
		{
			return this.OooOo0_._O.;
		}

		// Token: 0x060034F3 RID: 13555 RVA: 0x001615B4 File Offset: 0x0015F7B4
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

		// Token: 0x060034F4 RID: 13556 RVA: 0x00161654 File Offset: 0x0015F854
		[CompilerGenerated]
		internal virtual C1CommandDock <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x0016165C File Offset: 0x0015F85C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CommandDock A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x060034F6 RID: 13558 RVA: 0x00161665 File Offset: 0x0015F865
		[CompilerGenerated]
		internal virtual o_o___O___oO <<EMPTY_NAME>>()
		{
			return this.o_0o_0.o0O__O0.;
		}

		// Token: 0x060034F7 RID: 13559 RVA: 0x00161670 File Offset: 0x0015F870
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

		// Token: 0x060034F8 RID: 13560 RVA: 0x001616CE File Offset: 0x0015F8CE
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O0_0O0o00000._.;
		}

		// Token: 0x060034F9 RID: 13561 RVA: 0x001616D6 File Offset: 0x0015F8D6
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O0_0O0o00000._. = A_0;
		}

		// Token: 0x060034FA RID: 13562 RVA: 0x001616DF File Offset: 0x0015F8DF
		[CompilerGenerated]
		internal virtual Ooo0 <<EMPTY_NAME>>()
		{
			return this.OooOo0_._O.;
		}

		// Token: 0x060034FB RID: 13563 RVA: 0x001616E8 File Offset: 0x0015F8E8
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

		// Token: 0x060034FC RID: 13564 RVA: 0x0016172B File Offset: 0x0015F92B
		[CompilerGenerated]
		internal virtual C1CommandHolder <<EMPTY_NAME>>()
		{
			return this.O0_0O0o00000._.;
		}

		// Token: 0x060034FD RID: 13565 RVA: 0x00161733 File Offset: 0x0015F933
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CommandHolder A_0)
		{
			this.O0_0O0o00000._. = A_0;
		}

		// Token: 0x060034FE RID: 13566 RVA: 0x0016173C File Offset: 0x0015F93C
		[CompilerGenerated]
		internal virtual ToolTip <<EMPTY_NAME>>()
		{
			return this.o_0o_0.o0O__O0.;
		}

		// Token: 0x060034FF RID: 13567 RVA: 0x00161744 File Offset: 0x0015F944
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolTip A_0)
		{
			this.o_0o_0.o0O__O0. = A_0;
		}

		// Token: 0x06003500 RID: 13568 RVA: 0x0016174D File Offset: 0x0015F94D
		[CompilerGenerated]
		internal virtual System.Windows.Forms.Timer <<EMPTY_NAME>>()
		{
			return this.o_0o_0.o0O__O0.;
		}

		// Token: 0x06003501 RID: 13569 RVA: 0x00161758 File Offset: 0x0015F958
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

		// Token: 0x06003502 RID: 13570 RVA: 0x0016179B File Offset: 0x0015F99B
		[CompilerGenerated]
		internal virtual RibbonBottomToolBar <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x06003503 RID: 13571 RVA: 0x001617A3 File Offset: 0x0015F9A3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonBottomToolBar A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x001617AC File Offset: 0x0015F9AC
		[CompilerGenerated]
		internal virtual RibbonTopToolBar <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x06003505 RID: 13573 RVA: 0x001617B4 File Offset: 0x0015F9B4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonTopToolBar A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x06003506 RID: 13574 RVA: 0x001617BD File Offset: 0x0015F9BD
		[CompilerGenerated]
		internal virtual System.Windows.Forms.Timer <<EMPTY_NAME>>()
		{
			return this.O0O__.00_00_.;
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x001617C8 File Offset: 0x0015F9C8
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

		// Token: 0x06003508 RID: 13576 RVA: 0x0016180B File Offset: 0x0015FA0B
		[CompilerGenerated]
		private virtual RibbonQat <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x00161813 File Offset: 0x0015FA13
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(RibbonQat A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x0600350A RID: 13578 RVA: 0x0016181C File Offset: 0x0015FA1C
		[CompilerGenerated]
		private virtual RibbonTab <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x0600350B RID: 13579 RVA: 0x00161824 File Offset: 0x0015FA24
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(RibbonTab A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x0600350C RID: 13580 RVA: 0x0016182D File Offset: 0x0015FA2D
		[CompilerGenerated]
		private virtual ImageList <<EMPTY_NAME>>()
		{
			return this.o_0o_0.o0O__O0.;
		}

		// Token: 0x0600350D RID: 13581 RVA: 0x00161835 File Offset: 0x0015FA35
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(ImageList A_0)
		{
			this.o_0o_0.o0O__O0. = A_0;
		}

		// Token: 0x0600350E RID: 13582 RVA: 0x0016183E File Offset: 0x0015FA3E
		[CompilerGenerated]
		private virtual C1ThemeController <<EMPTY_NAME>>()
		{
			return this.OooOo0_._O.;
		}

		// Token: 0x0600350F RID: 13583 RVA: 0x00161848 File Offset: 0x0015FA48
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

		// Token: 0x06003510 RID: 13584 RVA: 0x001618A6 File Offset: 0x0015FAA6
		[CompilerGenerated]
		internal virtual RibbonLabel <<EMPTY_NAME>>()
		{
			return this.OooOo0_._O.;
		}

		// Token: 0x06003511 RID: 13585 RVA: 0x001618AE File Offset: 0x0015FAAE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonLabel A_0)
		{
			this.OooOo0_._O. = A_0;
		}

		// Token: 0x06003512 RID: 13586 RVA: 0x001618B7 File Offset: 0x0015FAB7
		[CompilerGenerated]
		internal virtual RibbonProgressBar <<EMPTY_NAME>>()
		{
			return this.o0oooO_.OO_o.;
		}

		// Token: 0x06003513 RID: 13587 RVA: 0x001618BF File Offset: 0x0015FABF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonProgressBar A_0)
		{
			this.o0oooO_.OO_o. = A_0;
		}

		// Token: 0x06003514 RID: 13588 RVA: 0x001618C8 File Offset: 0x0015FAC8
		[CompilerGenerated]
		internal virtual RibbonLabel <<EMPTY_NAME>>()
		{
			return this.O.o_O_oo__0.;
		}

		// Token: 0x06003515 RID: 13589 RVA: 0x001618D0 File Offset: 0x0015FAD0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonLabel A_0)
		{
			this.O.o_O_oo__0. = A_0;
		}

		// Token: 0x06003516 RID: 13590 RVA: 0x001618D9 File Offset: 0x0015FAD9
		[CompilerGenerated]
		internal virtual RibbonLabel <<EMPTY_NAME>>()
		{
			return this.O__o.O0.;
		}

		// Token: 0x06003517 RID: 13591 RVA: 0x001618E1 File Offset: 0x0015FAE1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RibbonLabel A_0)
		{
			this.O__o.O0. = A_0;
		}

		// Token: 0x06003518 RID: 13592 RVA: 0x001618EA File Offset: 0x0015FAEA
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O0_0O0o00000._.;
		}

		// Token: 0x06003519 RID: 13593 RVA: 0x001618F4 File Offset: 0x0015FAF4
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

		// Token: 0x0600351A RID: 13594 RVA: 0x00161952 File Offset: 0x0015FB52
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O.o_O_oo__0.;
		}

		// Token: 0x0600351B RID: 13595 RVA: 0x0016195C File Offset: 0x0015FB5C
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

		// Token: 0x0600351C RID: 13596 RVA: 0x001619BA File Offset: 0x0015FBBA
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.oO__O.OO0.;
		}

		// Token: 0x0600351D RID: 13597 RVA: 0x001619C4 File Offset: 0x0015FBC4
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

		// Token: 0x0600351E RID: 13598 RVA: 0x00161A22 File Offset: 0x0015FC22
		[CompilerGenerated]
		internal virtual FileSystemWatcher <<EMPTY_NAME>>()
		{
			return this.O0_0O0o00000._.;
		}

		// Token: 0x0600351F RID: 13599 RVA: 0x00161A2A File Offset: 0x0015FC2A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(FileSystemWatcher A_0)
		{
			this.O0_0O0o00000._. = A_0;
		}

		// Token: 0x06003520 RID: 13600 RVA: 0x00161A34 File Offset: 0x0015FC34
		internal void <<EMPTY_NAME>>()
		{
			int num2;
			int num5;
			object obj2;
			try
			{
				IL_00:
				int num = 1;
				this.OOOo_O.o_.(O00O0_oo_.O__o00o0.Ooo..ControlTheme);
				IL_12:
				num = 2;
				this.o0O._0OoOoOo.(O00O0_oo_.O__o00o0.Ooo..RibbonTheme);
				IL_24:
				num = 3;
				if (Operators.CompareString(this.oOo_Oo.0Oooo.().Font.Name, O00O0_oo_.O__o00o0.Ooo..GetRibbonFontName, true) == 0 && this.oOo_Oo.0Oooo.().Font.Size == (float)O00O0_oo_.O__o00o0.Ooo..GetRibbonFontSize)
				{
					goto IL_9C;
				}
				IL_65:
				num = 4;
				this.oOo_Oo.0Oooo.().Font = new Font(O00O0_oo_.O__o00o0.Ooo..GetRibbonFontName, (float)O00O0_oo_.O__o00o0.Ooo..GetRibbonFontSize, this.oOo_Oo.0Oooo.().Font.Style);
				IL_9C:
				num = 5;
				this.o_0o_0.o0O__O0. = null;
				IL_A5:
				num = 6;
				if (!base.Visible)
				{
					goto IL_BD;
				}
				IL_AF:
				num = 7;
				ShareLibriay.LockWindowUpdate(base.Handle);
				IL_BD:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_C4:
				num = 9;
				this.oO00_.O.().Visible = false;
				IL_D3:
				num = 10;
				if (this.OOo0.o..O._ooo0__.() == null)
				{
					goto IL_127;
				}
				IL_E3:
				num = 11;
				IEnumerator<Foxtable.Table> enumerator = this.OOo0.o..O._ooo0__.().GetEnumerator();
				while (enumerator.MoveNext())
				{
					Foxtable.Table a_ = enumerator.Current;
					IL_103:
					num = 12;
					O__OO0__O.Oo_.o_00oo.(a_);
					IL_10D:
					num = 13;
				}
				IL_119:
				num = 14;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_127:
				num = 15;
				this.o0O._o__O000o. = true;
				IL_131:
				num = 16;
				if (this.oO00_.O.().TabPages.Count <= 0)
				{
					goto IL_480;
				}
				IL_14A:
				num = 17;
				for (int i = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1; i >= 0; i += -1)
				{
					IL_16A:
					num = 18;
					C1DockingTabPage c1DockingTabPage = Main.O0.oOO00..oO00_.O.().TabPages[i];
					IL_185:
					num = 19;
					ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)c1DockingTabPage;
					IL_191:
					num = 20;
					Foxtable.Table table = ooOOoOoOo_O.O.o0ooo_0_oo_.();
					IL_19D:
					num = 21;
					ooOOoOoOo_O.O.o0ooo_0_oo_.(null);
					IL_1A8:
					num = 22;
					ooOOoOoOo_O.OO.Oo0ooO_.(null);
					IL_1B3:
					num = 23;
					O_O_o_o_O_o o_O_o_o_O_o = (O_O_o_o_O_o)ooOOoOoOo_O.Controls[0];
					IL_1CA:
					num = 24;
					IEnumerator enumerator2 = o_O_o_o_O_o.TabPages[0].Controls.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						object obj = enumerator2.Current;
						System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
						IL_1F9:
						num = 25;
						if (control is O0_0_oO0)
						{
							IL_208:
							num = 26;
							for (int j = control.Controls.Count - 1; j >= 0; j += -1)
							{
								IL_220:
								num = 27;
								System.Windows.Forms.Control control2 = control.Controls[j];
								IL_233:
								num = 28;
								if (control2 is O_O_o_o_O_o)
								{
									IL_242:
									num = 29;
									O_O_o_o_O_o o_O_o_o_O_o2 = (O_O_o_o_O_o)control2;
									IL_24E:
									num = 30;
									for (int k = o_O_o_o_O_o2.TabPages.Count - 1; k >= 0; k += -1)
									{
										IL_266:
										num = 31;
										C1DockingTabPage c1DockingTabPage2 = o_O_o_o_O_o2.TabPages[k];
										IL_279:
										num = 32;
										if (c1DockingTabPage2.Controls.Count > 0 && c1DockingTabPage2.Controls[0] is oO0__0Oo0)
										{
											IL_2A2:
											num = 33;
											oO0__0Oo0 oO0__0Oo = (oO0__0Oo0)c1DockingTabPage2.Controls[0];
											IL_2B9:
											num = 34;
											OOOoO__0_o0 ooooO__0_o = oO0__0Oo.o.OoO00OOo0O0o..View;
											IL_2CA:
											num = 35;
											oO0__0Oo.o.OoO00OOo0O0o..foxGrid = null;
											IL_2DA:
											num = 36;
											oO0__0Oo.o.OoO00OOo0O0o. = null;
											IL_2E5:
											num = 37;
											oO0__0Oo.SetDataBinding(null, null);
											IL_2F1:
											num = 38;
											ooooO__0_o.Dispose();
											IL_2FB:
											num = 39;
											oO0__0Oo.O0_o_0__o.0O.();
											IL_305:
											num = 40;
											oO0__0Oo.Controls.Clear();
											IL_314:
											num = 41;
											oO0__0Oo.Dispose();
										}
										IL_31E:
										num = 42;
										c1DockingTabPage2.Controls.Clear();
										IL_32D:
										num = 43;
										((O_O_o_o_O_o)control2).TabPages.RemoveAt(k);
										IL_343:
										num = 44;
										c1DockingTabPage2.Dispose();
										IL_34D:
										num = 45;
									}
									IL_35E:
									num = 46;
									o_O_o_o_O_o2.TabPages.Clear();
									IL_36D:
									num = 47;
									o_O_o_o_O_o2.Dispose();
									IL_377:
									o_O_o_o_O_o2 = null;
								}
								IL_37A:
								num = 49;
							}
							IL_38B:
							num = 50;
							O0_0_oO0 o0_0_oO = (O0_0_oO0)control;
							IL_397:
							num = 51;
							o0_0_oO.oo_O0O.0_o_0__.(null);
							IL_3A2:
							o0_0_oO = null;
						}
						IL_3A5:
						num = 53;
					}
					IL_3B4:
					num = 54;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
					IL_3CC:
					num = 55;
					ooOOoOoOo_O.Controls.Clear();
					IL_3DB:
					num = 56;
					if (table != null)
					{
						IL_3E2:
						num = 57;
						oO0__0Oo0 oO0__0Oo2 = table.foxGrid;
						IL_3EE:
						num = 58;
						OOOoO__0_o0 ooooO__0_o2 = table.View;
						IL_3FA:
						num = 59;
						table.foxGrid = null;
						IL_405:
						num = 60;
						oO0__0Oo2.o.OoO00OOo0O0o. = null;
						IL_410:
						num = 61;
						oO0__0Oo2.SetDataBinding(null, null);
						IL_41C:
						num = 62;
						ooooO__0_o2.Dispose();
						IL_426:
						num = 63;
						oO0__0Oo2.O0_o_0__o.0O.();
						IL_430:
						num = 64;
						oO0__0Oo2.Controls.Clear();
						IL_43F:
						num = 65;
						oO0__0Oo2.Dispose();
					}
					IL_449:
					ooOOoOoOo_O = null;
					IL_44C:
					num = 67;
					Main.O0.oOO00..oO00_.O.().TabPages.RemoveAt(i);
					IL_465:
					num = 68;
					c1DockingTabPage.Dispose();
					IL_46F:
					num = 69;
				}
				IL_480:
				num = 70;
				this.o0O._o__O000o. = false;
				IL_48A:
				num = 71;
				this.OOo0.o..oo0.ooOo_OO0O.();
				IL_498:
				num = 72;
				this.oO00_.O.().TabPages.Clear();
				IL_4AB:
				num = 73;
				OO_00oOO.O0O.__00oO00. = null;
				IL_4B4:
				num = 74;
				OO_00oOO.o.0oo__. = null;
				IL_4BD:
				num = 75;
				O00O0_oo_.OoO.oO0OO. = true;
				IL_4C6:
				num = 76;
				string text = OO_00oOO.ProjectPath + "Bin\\" + OooOOo.ooo_O.0.("") + ".Form.dll";
				IL_4E8:
				num = 77;
				if (!OO_00oOO.FileSys.FileExists(text))
				{
					goto IL_514;
				}
				IL_4F8:
				num = 78;
				byte[] rawAssembly = File.ReadAllBytes(text);
				IL_503:
				num = 79;
				O00O0_oo_.ooOo.O. = Assembly.Load(rawAssembly);
				goto IL_51D;
				IL_514:
				num = 81;
				O00O0_oo_.ooOo.O. = null;
				IL_51D:
				num = 82;
				IEnumerator<Foxtable.Table> enumerator3 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					Foxtable.Table table2 = enumerator3.Current;
					IL_53A:
					num = 83;
					if (!table2.IsRelation)
					{
						IL_549:
						num = 85;
						if (!table2.Name.StartsWith("_") && Operators.CompareString(OooOOo.O_o0._0_00., "", true) > 0)
						{
							IL_572:
							num = 86;
							Main.ProcessForm.O0O.O_O000o0O.(OooOOo.O_o0._0_00..Replace("{0}", table2.Name));
						}
						IL_595:
						num = 87;
						Application.DoEvents();
						IL_59D:
						num = 88;
						IEnumerator<Foxtable.Table> enumerator4 = OO_00oOO.Tables.GetEnumerator();
						while (enumerator4.MoveNext())
						{
							Foxtable.Table table3 = enumerator4.Current;
							IL_5BA:
							num = 89;
							if (table3.IsRelation)
							{
								IL_5C9:
								num = 91;
								if (table3.Name.StartsWith(table2.Name + "."))
								{
									IL_5EB:
									num = 92;
									table3.foxGrid.Visible = false;
									IL_5FB:
									num = 93;
									base.Controls.Add(table3.foxGrid);
									IL_610:
									num = 94;
									table3.o.____O_.(true);
									IL_61C:
									num = 95;
									base.Controls.Remove(table3.foxGrid);
									IL_631:
									num = 96;
									table3.foxGrid.Visible = true;
									IL_641:
									num = 97;
									table3.foxGrid.Cols.DefaultSize = 98;
								}
							}
							IL_657:
							num = 98;
						}
						IL_666:
						num = 99;
						if (enumerator4 != null)
						{
							enumerator4.Dispose();
						}
						IL_674:
						num = 100;
						ooOOoOoOo_O value = new ooOOoOoOo_O(table2);
						IL_680:
						num = 101;
						this.oO00_.O.().TabPages.Add(value);
						IL_696:
						num = 102;
						table2.o0000o0.00_.(true);
						IL_6A1:
						num = 103;
						table2.o.____O_.(true);
						IL_6AD:
						num = 104;
						table2.foxGrid.O._00_0_. = table2.foxGrid.BottomRow;
						IL_6C8:
						num = 105;
						table2.foxGrid.Cols.DefaultSize = 98;
					}
					IL_6DE:
					num = 106;
				}
				IL_6ED:
				num = 107;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
				IL_6FB:
				num = 108;
				IEnumerator<Foxtable.Table> enumerator5 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					Foxtable.Table table4 = enumerator5.Current;
					IL_718:
					num = 109;
					if (table4.IsRelation)
					{
						IL_724:
						num = 110;
						if (table4.foxGrid.FindForm() == null)
						{
							IL_738:
							num = 112;
							if (table4._frdAutoOpen)
							{
								IL_744:
								num = 113;
								table4.Visible = true;
							}
							IL_74F:
							num = 114;
							table4.foxGrid.O._00_0_. = table4.foxGrid.BottomRow;
						}
					}
					else
					{
						IL_76F:
						num = 116;
						if (table4.TableType == TableTypeEnum.Normal && !table4.View.O_O_OoO.0O.())
						{
							IL_78F:
							num = 117;
							IEnumerator<Col> enumerator6 = table4.Cols.GetEnumerator();
							while (enumerator6.MoveNext())
							{
								Col col = enumerator6.Current;
								IL_7AB:
								num = 118;
								if (col.DataCol.ExtendType == ExtendTypeEnum.Images || col.DataCol.ExtendType == ExtendTypeEnum.Files || (col.DataCol.IsString && (col.DataCol.MaxLength == -1 || col.DataCol.MaxLength > 2048)))
								{
									IL_7FC:
									num = 119;
									if (col.DataCol.AutoOpen)
									{
										IL_80D:
										num = 120;
										col.OpenWindow(0);
									}
								}
								IL_818:
								num = 121;
							}
							IL_827:
							num = 122;
							if (enumerator6 != null)
							{
								enumerator6.Dispose();
							}
						}
					}
					IL_835:
					num = 123;
				}
				IL_844:
				num = 124;
				if (enumerator5 != null)
				{
					enumerator5.Dispose();
				}
				IL_852:
				num = 125;
				O00O0_oo_.O__o00o0.Ooo..O0OO_O0_0._o0.();
				IL_85F:
				num = 126;
				this.o.0_OO0OO. = this.o0_O._oO00_0O.(false);
				IL_86F:
				num = 127;
				if (this.o.0_OO0OO. == 2)
				{
					goto IL_887;
				}
				IL_87B:
				num = 128;
				this.O00O.O.();
				IL_887:
				num = 129;
				IEnumerator<DataTable> enumerator7 = OO_00oOO.DataTables.GetEnumerator();
				while (enumerator7.MoveNext())
				{
					DataTable dataTable = enumerator7.Current;
					IL_8A4:
					num = 130;
					dataTable.Oo_o.o0.();
					IL_8B1:
					num = 131;
				}
				IL_8C0:
				num = 132;
				if (enumerator7 != null)
				{
					enumerator7.Dispose();
				}
				IL_8D1:
				num = 133;
				if (this.oO00_.O.().TabPages.Count != 0)
				{
					goto IL_9A9;
				}
				IL_8EC:
				num = 134;
				string text2 = "一二三四五六七八九十";
				IL_8F9:
				num = 135;
				DataTableBuilder dataTableBuilder = new DataTableBuilder("表1");
				IL_90B:
				num = 136;
				int num3 = 1;
				do
				{
					IL_914:
					num = 137;
					dataTableBuilder.AddDef("第" + Conversions.ToString(text2[num3 - 1]) + "列", typeof(string), 32);
					IL_94C:
					num = 138;
					num3++;
				}
				while (num3 <= 10);
				IL_95E:
				num = 139;
				dataTableBuilder.Build(false);
				IL_96D:
				num = 140;
				OO_00oOO.Tables["表1"].AddNew(10);
				IL_98A:
				num = 141;
				OO_00oOO.DataTables["表1"].BaseTable.AcceptChanges();
				IL_9A9:
				num = 142;
				this.oO00_.O.().Visible = true;
				IL_9BB:
				num = 143;
				string a_2 = "LoadUserSetting_" + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_9DD:
				num = 144;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_2, null, true, this.OOo0.o., false);
				IL_9F9:
				num = 145;
				this.oO00_.O.().ShowTabs = O00O0_oo_.O__o00o0.Ooo..ShowTableCaption;
				IL_A14:
				num = 146;
				this.oO00_.O.().CanMoveTabs = O00O0_oo_.O__o00o0.Ooo..AllowMoveTable;
				IL_A2F:
				num = 147;
				this.oO00_.O.().ShowTabList = O00O0_oo_.O__o00o0.Ooo..ShowTableList;
				IL_A4A:
				num = 148;
				this.oO00_.O.().CanCloseTabs = O00O0_oo_.O__o00o0.Ooo..ShowCloseButton;
				IL_A65:
				num = 149;
				this.oO00_.O.().CloseBox = O00O0_oo_.O__o00o0.Ooo..CloseButton;
				IL_A80:
				num = 150;
				Dictionary<string, OOOoO__0_o0>.ValueCollection.Enumerator enumerator8 = O00O0_oo_.o.0_o0.().Values.GetEnumerator();
				while (enumerator8.MoveNext())
				{
					OOOoO__0_o0 ooooO__0_o3 = enumerator8.Current;
					IL_AA2:
					num = 151;
					if (ooooO__0_o3.Oo_OOooO_.oo.() && !ooooO__0_o3.O_.o_oOo_O.().OO__oO.Oo0Oo_.())
					{
						IL_ABF:
						num = 152;
						ooooO__0_o3.set_Filter(ooooO__0_o3.get_Filter());
					}
					IL_AD3:
					num = 153;
				}
				IL_AE2:
				num = 154;
				((IDisposable)enumerator8).Dispose();
				IL_AF5:
				num = 155;
				if (!OO_00oOO.FileSys.FileExists(OO_00oOO.ApplicationPath + "Foxtable.ico"))
				{
					goto IL_B36;
				}
				IL_B16:
				num = 156;
				base.Icon = new Icon(OO_00oOO.ApplicationPath + "Foxtable.ico");
				IL_B36:
				num = 157;
				IEnumerator<Foxtable.Table> enumerator9 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator9.MoveNext())
				{
					Foxtable.Table table5 = enumerator9.Current;
					IL_B53:
					num = 158;
					if (table5.Grid.FindForm() != null)
					{
						IL_B67:
						num = 159;
						if (table5.Grid.RowSel == table5.Grid.Rows.Fixed)
						{
							IL_B8C:
							num = 160;
							table5.Grid.ScrollPosition = new Point(0, 0);
						}
					}
					IL_BA5:
					num = 161;
				}
				IL_BB4:
				num = 162;
				if (enumerator9 != null)
				{
					enumerator9.Dispose();
				}
				IL_BC5:
				num = 163;
				O00O0_oo_.O__o00o0.Ooo..o0Oo.00_0. = o__Oo__OOO0_.oo00__O0_._oO.(O00O0_oo_.O__o00o0.Ooo..o.oOo000O0.(), "ribbon", "code");
				IL_BEE:
				num = 164;
				O00O0_oo_.O__o00o0.Ooo..O_00.oO0. = o__Oo__OOO0_.oo00__O0_._oO.(O00O0_oo_.O__o00o0.Ooo..oo0_.O0_OO0o0O.(), "ribbon", "code");
				IL_C17:
				num = 165;
				if (!base.Visible)
				{
					goto IL_C36;
				}
				IL_C25:
				num = 166;
				ShareLibriay.LockWindowUpdate(IntPtr.Zero);
				IL_C36:
				num = 167;
				if (this.oO00_.O.().SelectedTab == null)
				{
					goto IL_C7E;
				}
				IL_C49:
				num = 168;
				if (this.oO00_.O.().SelectedTab.Controls.Count <= 0)
				{
					goto IL_C7E;
				}
				IL_C67:
				num = 169;
				this.oO00_.O.().SelectedTab.Focus();
				IL_C7E:
				num = 170;
				OO_00oOO.Vars["SysUpdatePrintInfo"] = true;
				IL_C99:
				num = 171;
				Main.O0_.O0__000_O.();
				IL_CA4:
				num = 172;
				if (this.OOOO_O00.__0.().TabPages.Count != 0)
				{
					goto IL_CCE;
				}
				IL_CBC:
				num = 173;
				this.OOOO_O00.__0.().Visible = false;
				IL_CCE:
				num = 174;
				this.o.OOO.();
				IL_CDA:
				num = 175;
				if (O00O0_oo_.O__o00o0.Ooo..MaxForm)
				{
					goto IL_DBC;
				}
				IL_CEF:
				num = 176;
				O0_0_O__.SetForegroundWindow(base.Handle);
				IL_D01:
				num = 177;
				if (!O00O0_oo_.O__o00o0.Ooo..AllowResize)
				{
					goto IL_D22;
				}
				IL_D13:
				num = 178;
				base.FormBorderStyle = FormBorderStyle.Sizable;
				goto IL_D2F;
				IL_D22:
				num = 180;
				base.FormBorderStyle = FormBorderStyle.FixedDialog;
				IL_D2F:
				num = 181;
				base.WindowState = FormWindowState.Normal;
				IL_D3C:
				num = 182;
				base.Size = new Size(Math.Max(400, O00O0_oo_.O__o00o0.Ooo..FormWidth), Math.Max(400, O00O0_oo_.O__o00o0.Ooo..FormHeight));
				IL_D75:
				num = 183;
				base.WindowState = FormWindowState.Normal;
				IL_D82:
				num = 184;
				base.MaximizeBox = O00O0_oo_.O__o00o0.Ooo..MaximizeBox;
				IL_D98:
				num = 185;
				base.MinimizeBox = O00O0_oo_.O__o00o0.Ooo..MinimizeBox;
				IL_DAE:
				num = 186;
				base.CenterToScreen();
				goto IL_DDB;
				IL_DBC:
				num = 188;
				O0_0_O__.SetForegroundWindow(base.Handle);
				IL_DCE:
				num = 189;
				base.WindowState = FormWindowState.Maximized;
				IL_DDB:
				num = 190;
				if (OO_00oOO.User.Type != UserTypeEnum.Developer || !O00O0_oo_.Ooo_Oo.O0ooO.(O00O0_oo_.O__o00o0.Ooo.))
				{
					goto IL_E06;
				}
				IL_DF9:
				num = 191;
				base.WindowState = FormWindowState.Maximized;
				IL_E06:
				num = 192;
				this.OOo0.o. = DateTime.Now;
				IL_E17:
				num = 193;
				this.O.0o_Oo0__.(new FileSystemWatcher());
				IL_E28:
				num = 194;
				this.oOo_Oo.0Oooo.().Path = OO_00oOO.ProjectPath + "Bin";
				IL_E48:
				num = 195;
				this.oOo_Oo.0Oooo.().EnableRaisingEvents = true;
				IL_E5A:
				goto IL_11BC;
				IL_E5F:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_117D:
				goto IL_11B1;
				IL_117F:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_118F:;
			}
			catch when (endfilter(obj2 is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_117F;
			}
			IL_11B1:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_11BC:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x00162C24 File Offset: 0x00160E24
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

		// Token: 0x06003522 RID: 13602 RVA: 0x00162E0C File Offset: 0x0016100C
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

		// Token: 0x06003523 RID: 13603 RVA: 0x00162E98 File Offset: 0x00161098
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

		// Token: 0x06003524 RID: 13604 RVA: 0x00162F18 File Offset: 0x00161118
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
							this.Text = "Foxtable - " + Foxtable.My.c.oo0o__o00O._.().FileSystem.GetName(OO_00oOO.ProjectFile);
						}
						return 0;
					}
					OO_00oOO.SystemMenu = true;
					this.O0O_oO_.o0Oo0_. = true;
					O00O0_oo_.OO_0.0o. = null;
					if (!Foxtable.My.c.oo0o__o00O._.().FileSystem.FileExists(O00O0_oo_.o_O0_.O0.()))
					{
						return 0;
					}
					O00O0_oo_.Oo.O_. = Foxtable.My.c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + "\\Images\\";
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
						O00O0_oo_.OO_0.0o. = null;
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
						O00O0_oo_.OO_0.0o. = null;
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
				O00O0_oo_.Oo.O_. = Foxtable.My.c.oo0o__o00O._.().FileSystem.GetParentPath(OO_00oOO.ProjectFile) + "\\Images\\";
			}
			return result;
		}

		// Token: 0x06003525 RID: 13605 RVA: 0x00163244 File Offset: 0x00161444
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

		// Token: 0x06003526 RID: 13606 RVA: 0x001632B4 File Offset: 0x001614B4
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

		// Token: 0x06003527 RID: 13607 RVA: 0x001633F4 File Offset: 0x001615F4
		private void <<EMPTY_NAME>>(object A_0, ControlEventArgs A_1)
		{
			if (OO_00oOO.SystemReady)
			{
				this.o_.o0.();
			}
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x00163404 File Offset: 0x00161604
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

		// Token: 0x06003529 RID: 13609 RVA: 0x001635F8 File Offset: 0x001617F8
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

		// Token: 0x0600352A RID: 13610 RVA: 0x0016361C File Offset: 0x0016181C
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

		// Token: 0x0600352B RID: 13611 RVA: 0x0016371C File Offset: 0x0016191C
		public ji()
		{
			int a_ = 16;
			base..ctor();
			base.FormClosed += this.oOo_Oo.0Oooo.;
			base.FormClosing += this.oOo_Oo.0Oooo.;
			base.KeyDown += this.oOo_Oo.0Oooo.;
			base.Load += this.OO.O00oooO000_.;
			base.SizeChanged += this.O0Ooo.Oo.;
			this.o.0_OO0OO. = null;
			this.O.o_O_oo__0. = false;
			this.OOo0.o. = new oOo_o_o00OOO();
			this.O.o_O_oo__0. = DateTime.Now;
			this.OOo0.o. = oo0_0OO00O.b("䌝", a_);
			this.OOOoO_o.0_0_0. = oo0_0OO00O.b("䌝辢", a_);
			try
			{
				foreach (string text in OO_00oOO.FileSys.GetFiles(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("즠욢좤슦\udaa8", a_), Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, new string[]
				{
					oo0_0OO00O.b("떞辠삢钤펦솨캪사쪮쮰", a_)
				}))
				{
					if (text.IndexOf(oo0_0OO00O.b("僠\ud9f1", a_)) <= 0)
					{
						if (Operators.CompareString(OO_00oOO.FileSys.GetName(text), oo0_0OO00O.b("킞잠얢첤쒦첨馪鶬麮芰잴튶\udcb8햺鎼\udcbe럂귄ꋆ꓈껊럌", a_), true) == 0)
						{
							C1ThemeController.UnregisterTheme(oo0_0OO00O.b("킞잠얢첤쒦첨馪鶬麮芰잴튶\udcb8햺", a_));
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
			this.o.0_OO0OO. = C1ThemeController.GetThemeByName(oo0_0OO00O.b("킞잠얢첤쒦첨馪鶬麮芰잴튶\udcb8햺", a_), false).Children[oo0_0OO00O.b("\udc9e邠첤얦쮨쒪쎬", a_)].Children[oo0_0OO00O.b("\ud89e펠첢키힦\udaa8", a_)].Children[oo0_0OO00O.b("\ud99e캠춢톤", a_)];
			this.o.O0_00.();
			C1ThemeController.ApplicationTheme = oo0_0OO00O.b("즞醢閤隦骨\udfac쪮풰\uddb2", a_);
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

		// Token: 0x0600352C RID: 13612 RVA: 0x001639C0 File Offset: 0x00161BC0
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

		// Token: 0x0600352D RID: 13613 RVA: 0x00163B04 File Offset: 0x00161D04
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
			object objectValue = RuntimeHelpers.GetObjectValue(Foxtable.My.c.oo0o__o00O._.().Registry.GetValue(keyName, "LastDate", DateTime.Today));
			DateTime t;
			if (objectValue != null)
			{
				DateTime.TryParse(objectValue.ToString(), out t);
			}
			if (DateTime.Compare(t, DateTime.Today) != 0)
			{
				Foxtable.My.c.oo0o__o00O._.().Registry.SetValue(keyName, "LastDate", DateTime.Today);
				objectValue = RuntimeHelpers.GetObjectValue(Foxtable.My.c.oo0o__o00O._.().Registry.GetValue(keyName, "Count", 0));
				int num;
				if (objectValue != null)
				{
					int.TryParse(objectValue.ToString(), out num);
				}
				num++;
				Foxtable.My.c.oo0o__o00O._.().Registry.SetValue(keyName, "Count", num);
			}
		}

		// Token: 0x0600352E RID: 13614 RVA: 0x00163C70 File Offset: 0x00161E70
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

		// Token: 0x0600352F RID: 13615 RVA: 0x00163D30 File Offset: 0x00161F30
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
					c1TopicLink.Text = Conversions.ToString(num2 + 1) + "." + Foxtable.My.c.oo0o__o00O._.().FileSystem.GetName(O00O0_oo_.OO_0.0o.[num2]);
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

		// Token: 0x06003530 RID: 13616 RVA: 0x00163E9C File Offset: 0x0016209C
		private void <<EMPTY_NAME>>(object A_0, RibbonEventArgs A_1)
		{
			int a_ = 3;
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
				string text = A_1.EventType.ToString() + oo0_0OO00O.b("춑", a_);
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
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_2, null, false, this.OOOoO_o.0_0_0. + oo0_0OO00O.b("秎謃⤞瘂闱", a_), false);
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
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_4, null, false, this.OOOoO_o.0_0_0. + oo0_0OO00O.b("駫ᯍ䨖췄", a_), false);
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
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_6, null, false, this.OOOoO_o.0_0_0. + oo0_0OO00O.b("\udf00﫬駽", a_), false);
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
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_8, null, false, this.OOOoO_o.0_0_0. + oo0_0OO00O.b("食燎響", a_), false);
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
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_10, null, false, this.OOOoO_o.0_0_0. + oo0_0OO00O.b("駟燎響", a_), false);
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
				if (Operators.CompareString(text, oo0_0OO00O.b("솑歹ﶗ蓮ﮝ쒟쪣슥춧튩욭톯\udcb1펳펵\udcb7", a_), true) != 0)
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
				string a_16 = oo0_0OO00O.b("\udb91\ud999쎟즡ﮣ", a_) + Conversions.ToString(gallery.O0OOOOOO.o_..Tag);
				IL_6D7:
				num2 = 83;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_16, new object[]
				{
					ribbonGalleryEventArgs
				}, false, this.OOOoO_o.0_0_0. + gallery.Name, false);
				goto IL_9F7;
				IL_70B:
				num2 = 85;
				a_16 = oo0_0OO00O.b("\udb91즙鍊얟송킣쎥첧", a_) + Conversions.ToString(gallery.O0OOOOOO.o_..Tag);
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
				if (OO_00oOO.CurrentTable == null || Operators.CompareString(A_1.EventType.ToString(), oo0_0OO00O.b("톑ﾕﮗ", a_), true) != 0)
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
				if (Operators.CompareString(button.Name, oo0_0OO00O.b("풑ﮓ킗ﮝ힡킣튥잧쒩", a_), true) == 0)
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

		// Token: 0x06003531 RID: 13617 RVA: 0x00165B80 File Offset: 0x00163D80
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

		// Token: 0x06003532 RID: 13618 RVA: 0x00165C24 File Offset: 0x00163E24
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
				if (this.a == null)
				{
					Interlocked.CompareExchange<StaticLocalInitFlag>(ref this.a, new StaticLocalInitFlag(), null);
				}
				bool flag = false;
				try
				{
					Monitor.Enter(this.a, ref flag);
					if (this.a.State == 0)
					{
						this.a.State = 2;
						this.c = 0;
					}
					else if (this.a.State == 2)
					{
						throw new IncompleteInitialization();
					}
				}
				finally
				{
					this.a.State = 1;
					if (flag)
					{
						Monitor.Exit(this.a);
					}
				}
				IL_B7:
				num2 = 8;
				if (this.OOOoO_o.0_0_0. != 0 || (DateTime.Now - this.OOo0.o.).TotalSeconds <= 1.0 || !OO_00oOO.SystemReady)
				{
					goto IL_15E;
				}
				IL_EF:
				num2 = 9;
				this.OOOoO_o.0_0_0. = Conversions.ToInteger(OO_00oOO.Registry.GetValue("HKEY_CURRENT_USER\\Software\\Foxtable", "FirstTime", 0));
				IL_117:
				num2 = 10;
				if (this.OOOoO_o.0_0_0. != 0)
				{
					goto IL_15E;
				}
				IL_122:
				num2 = 11;
				this.OOOoO_o.0_0_0. = 1;
				IL_12C:
				num2 = 12;
				if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) != 0)
				{
					goto IL_15E;
				}
				IL_141:
				num2 = 13;
				OO_00oOO.Registry.SetValue("HKEY_CURRENT_USER\\Software\\Foxtable", "FirstTime", 1);
				IL_15E:
				num2 = 14;
				if (!this.O._Oo_OO_000O. || !OO_00oOO.SystemReady)
				{
					goto IL_192;
				}
				IL_170:
				num2 = 15;
				this.O._Oo_OO_000O. = false;
				IL_17A:
				num2 = 16;
				if (!OO_00oOO.TableCaptionVisible)
				{
					goto IL_192;
				}
				IL_184:
				num2 = 17;
				this.oO00_.O.().ScrollToSelectedTab();
				IL_192:
				num2 = 18;
				if (base.ActiveControl == this.oOo_Oo.0Oooo.() || base.ActiveControl == null)
				{
					goto IL_288;
				}
				IL_1B1:
				num2 = 19;
				if (base.ActiveControl.CanFocus)
				{
					goto IL_264;
				}
				IL_1C4:
				num2 = 20;
				if (OO_00oOO.CurrentTable == null || !OO_00oOO.CurrentTable.foxGrid.CanFocus || !Main.O0.oOO00..Visible)
				{
					goto IL_215;
				}
				IL_1EB:
				num2 = 21;
				if (OO_00oOO.CurrentTable.foxGrid.FindForm() != this)
				{
					goto IL_264;
				}
				IL_200:
				num2 = 22;
				OO_00oOO.CurrentTable.foxGrid.Focus();
				goto IL_264;
				IL_215:
				num2 = 24;
				if (OO_00oOO.MainTable == null || !OO_00oOO.MainTable.foxGrid.CanFocus || !Main.O0.oOO00..Visible)
				{
					goto IL_264;
				}
				IL_23C:
				num2 = 25;
				if (OO_00oOO.CurrentTable.foxGrid.FindForm() != this)
				{
					goto IL_264;
				}
				IL_251:
				num2 = 26;
				OO_00oOO.MainTable.foxGrid.Focus();
				IL_264:
				num2 = 27;
				if (!base.ActiveControl.CanFocus)
				{
					goto IL_288;
				}
				IL_274:
				num2 = 28;
				this.o_0o_0.o0O__O0. = O0_0_O__.oO.0oO_0O.(base.Controls);
				IL_288:
				num2 = 29;
				if (OO_00oOO.DataTables == null)
				{
					goto IL_32D;
				}
				IL_295:
				num2 = 30;
				IEnumerator<DataTable> enumerator = OO_00oOO.DataTables.GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataTable dataTable = enumerator.Current;
					IL_2AF:
					num2 = 31;
					if (dataTable.oO0__.o0O0O.)
					{
						IL_2BB:
						num2 = 32;
						if (OO_00oOO.SystemReady && !O00O0_oo_.Oo.__O.)
						{
							IL_2CC:
							num2 = 33;
							dataTable.oO0__.o0O0O. = false;
							IL_2D7:
							num2 = 34;
							dataTable.o0_O_O_00.o0_.();
						}
					}
					IL_2E1:
					num2 = 35;
					if (dataTable.OO0OoO.O0oO_O_.)
					{
						IL_2ED:
						num2 = 36;
						if (OO_00oOO.SystemReady && !O00O0_oo_.Oo.__O.)
						{
							IL_2FE:
							num2 = 37;
							dataTable.OO0OoO.O0oO_O_. = false;
							IL_309:
							num2 = 38;
							dataTable.oO._OO_0__0o.();
						}
					}
					IL_313:
					num2 = 39;
				}
				IL_31F:
				num2 = 40;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_32D:
				num2 = 41;
				if (OO_00oOO.MainTable == null || OO_00oOO.CurrentTable == null)
				{
					goto IL_9C0;
				}
				IL_344:
				num2 = 42;
				if (!this.o00.oOOo0oOo_. || this.a % 3 != 0)
				{
					goto IL_3E9;
				}
				IL_35F:
				num2 = 43;
				this.o00.oOOo0oOo_. = false;
				IL_369:
				num2 = 44;
				IEnumerator<Foxtable.WinForm.Form> enumerator2 = OO_00oOO.Forms.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					Foxtable.WinForm.Form form = enumerator2.Current;
					IL_383:
					num2 = 45;
					if (form.Opened)
					{
						IL_38F:
						num2 = 46;
						IEnumerator<Foxtable.WinForm.Control> enumerator3 = form.Controls.GetEnumerator();
						while (enumerator3.MoveNext())
						{
							Foxtable.WinForm.Control control = enumerator3.Current;
							IL_3AB:
							num2 = 47;
							control.RefrshReadonly();
							IL_3B5:
							num2 = 48;
						}
						IL_3C1:
						num2 = 49;
						if (enumerator3 != null)
						{
							enumerator3.Dispose();
						}
					}
					IL_3CF:
					num2 = 50;
				}
				IL_3DB:
				num2 = 51;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_3E9:
				num2 = 52;
				oO0__0Oo0 oO0__0Oo = OO_00oOO.MainTable.foxGrid;
				IL_3F8:
				num2 = 53;
				if (oO0__0Oo.Row >= oO0__0Oo.Rows.Fixed || oO0__0Oo.Rows.Count <= oO0__0Oo.Rows.Fixed)
				{
					goto IL_440;
				}
				IL_42A:
				num2 = 54;
				oO0__0Oo.Row = oO0__0Oo.Rows.Fixed;
				IL_440:
				oO0__0Oo = null;
				IL_443:
				num2 = 56;
				if (OO_00oOO.MainTable == OO_00oOO.CurrentTable)
				{
					goto IL_4AF;
				}
				IL_452:
				num2 = 57;
				oO0__0Oo0 oO0__0Oo2 = OO_00oOO.CurrentTable.foxGrid;
				IL_461:
				num2 = 58;
				if (!(oO0__0Oo2.Row < oO0__0Oo2.Rows.Fixed & oO0__0Oo2.Rows.Count > oO0__0Oo2.Rows.Fixed))
				{
					goto IL_4AC;
				}
				IL_496:
				num2 = 59;
				oO0__0Oo2.Row = oO0__0Oo2.Rows.Fixed;
				IL_4AC:
				oO0__0Oo2 = null;
				IL_4AF:
				num2 = 61;
				this.a++;
				IL_4C0:
				num2 = 62;
				if (this.a != 1)
				{
					goto IL_538;
				}
				IL_4CC:
				num2 = 63;
				if (!O00O0_oo_.Oo.O_.)
				{
					goto IL_9C0;
				}
				IL_4D9:
				num2 = 64;
				string a_ = "SystemIdle_" + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				IL_4F8:
				num2 = 65;
				if (O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_, null, false, "", false))
				{
					goto IL_9C0;
				}
				IL_514:
				num2 = 66;
				O00O0_oo_.Oo.O_. = false;
				IL_51D:
				num2 = 67;
				MessageBox.Show("菜单的SystemIdle事件执行过程中发生错误，将暂停执行该事件，请及时修改事件代码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				goto IL_9C0;
				IL_538:
				num2 = 69;
				if (this.a != 2)
				{
					goto IL_574;
				}
				IL_544:
				num2 = 70;
				if (!this.oOo0_.0__ooo.)
				{
					goto IL_9C0;
				}
				IL_552:
				num2 = 71;
				this.oOo0_.0__ooo. = false;
				IL_55C:
				num2 = 72;
				OO_00oOO.Functions.oOoo0oOOo_._Oo.(false, "");
				goto IL_9C0;
				IL_574:
				num2 = 74;
				if (this.a != 3)
				{
					goto IL_6AF;
				}
				IL_583:
				num2 = 75;
				IEnumerator<Foxtable.Table> enumerator4 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					Foxtable.Table table = enumerator4.Current;
					IL_5A0:
					num2 = 76;
					if (table.TableType == TableTypeEnum.Normal && !table.IsRelation && table.foxGrid.FindForm() == null)
					{
						IL_5CC:
						num2 = 78;
						if (this.oO00_.O.().TabPages[table.Name] != null)
						{
							IL_5EB:
							num2 = 79;
							int num3 = 0;
							IL_5F1:
							num2 = 80;
							IEnumerator enumerator5 = ((ooOOoOoOo_O)this.oO00_.O.().TabPages[table.Name]).O.o0ooo_0_oo_.().TabPages[0].Controls.GetEnumerator();
							while (enumerator5.MoveNext())
							{
								object obj = enumerator5.Current;
								System.Windows.Forms.Control control2 = (System.Windows.Forms.Control)obj;
								IL_63C:
								num2 = 81;
								if (control2 is FormPanel)
								{
									IL_648:
									num2 = 82;
									num3 = 1;
									break;
								}
								IL_650:
								num2 = 84;
							}
							IL_65C:
							num2 = 85;
							if (enumerator5 is IDisposable)
							{
								(enumerator5 as IDisposable).Dispose();
							}
							IL_674:
							num2 = 86;
							if (num3 == 0)
							{
								IL_67B:
								num2 = 87;
								O_0_OoOoO.o0O0Oo_O.oOO0.(table.foxGrid);
							}
						}
					}
					IL_68A:
					num2 = 88;
				}
				IL_699:
				num2 = 89;
				if (enumerator4 != null)
				{
					enumerator4.Dispose();
					goto IL_9C0;
				}
				goto IL_9C0;
				IL_6AF:
				num2 = 91;
				if (this.a != 4)
				{
					goto IL_7B0;
				}
				IL_6BE:
				num2 = 92;
				if (!this.OOOO_OOO.oO_o_.)
				{
					goto IL_71E;
				}
				IL_6C9:
				num2 = 93;
				this.OOOO_OOO.oO_o_. = false;
				IL_6D3:
				num2 = 94;
				string path = OO_00oOO.ProjectPath + "Bin\\" + OooOOo.ooo_O.0.("") + ".Project.dll";
				IL_6F6:
				num2 = 95;
				byte[] rawAssembly = File.ReadAllBytes(path);
				IL_702:
				num2 = 96;
				O00O0_oo_.O___.O_0OoO. = Assembly.Load(rawAssembly);
				IL_711:
				num2 = 97;
				O00O0_oo_.O__o00o0.Ooo..Oo.0oOoO.();
				IL_71E:
				num2 = 98;
				if (!OO_00oOO.Forms.Oo._O_.)
				{
					goto IL_9C0;
				}
				IL_730:
				num2 = 99;
				OO_00oOO.Forms.Oo._O_. = false;
				IL_73E:
				num2 = 100;
				IEnumerator<Foxtable.WinForm.Form> enumerator6 = OO_00oOO.Forms.GetEnumerator();
				while (enumerator6.MoveNext())
				{
					Foxtable.WinForm.Form form2 = enumerator6.Current;
					IL_758:
					num2 = 101;
					if (form2.Opened)
					{
						IL_764:
						num2 = 102;
						O_0OOo0o0 o_0OOo0o = new O_0OOo0o0();
						IL_76E:
						num2 = 103;
						form2.Panel.Controls.Add(o_0OOo0o);
						IL_784:
						num2 = 104;
						o_0OOo0o.BringToFront();
					}
					IL_78E:
					num2 = 105;
				}
				IL_79A:
				num2 = 106;
				if (enumerator6 != null)
				{
					enumerator6.Dispose();
					goto IL_9C0;
				}
				goto IL_9C0;
				IL_7B0:
				num2 = 108;
				if (this.a != 5)
				{
					goto IL_81F;
				}
				IL_7BC:
				num2 = 109;
				if (!O00O0_oo_.O00oO_.0.)
				{
					goto IL_9C0;
				}
				IL_7C9:
				num2 = 110;
				if (O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "SystemIdle", null, false, "", false))
				{
					goto IL_804;
				}
				IL_7E5:
				num2 = 111;
				O00O0_oo_.O00oO_.0. = false;
				IL_7EE:
				num2 = 112;
				MessageBox.Show("项目的SystemIdle事件执行过程中发生错误，将暂停执行该事件，请及时修改事件代码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				IL_804:
				num2 = 113;
				if (DataTableProperty.Connected)
				{
					goto IL_9C0;
				}
				IL_811:
				num2 = 114;
				O00O0_oo_.O___.O_0OoO. = null;
				goto IL_B21;
				IL_81F:
				num2 = 117;
				if (this.a != 6)
				{
					goto IL_87E;
				}
				IL_82B:
				num2 = 118;
				IEnumerator<DataTable> enumerator7 = OO_00oOO.DataTables.GetEnumerator();
				while (enumerator7.MoveNext())
				{
					DataTable dataTable2 = enumerator7.Current;
					IL_845:
					num2 = 119;
					if (dataTable2.oOoo.oO__.)
					{
						IL_851:
						num2 = 120;
						dataTable2.o0o0.o.(false);
					}
					IL_85C:
					num2 = 121;
				}
				IL_868:
				num2 = 122;
				if (enumerator7 != null)
				{
					enumerator7.Dispose();
					goto IL_9C0;
				}
				goto IL_9C0;
				IL_87E:
				num2 = 124;
				if (this.a != 7)
				{
					goto IL_9C0;
				}
				IL_88D:
				num2 = 125;
				this.b++;
				IL_89E:
				num2 = 126;
				if (this.b != 500)
				{
					goto IL_96D;
				}
				IL_8B1:
				num2 = 127;
				this.b = 0;
				IL_8BB:
				num2 = 128;
				if (O00O0_oo_.a())
				{
					goto IL_96D;
				}
				IL_8CB:
				num2 = 129;
				IEnumerator<Foxtable.WinForm.Form> enumerator8 = OO_00oOO.Forms.GetEnumerator();
				while (enumerator8.MoveNext())
				{
					Foxtable.WinForm.Form form3 = enumerator8.Current;
					IL_8E8:
					num2 = 130;
					if (form3.Opened)
					{
						IL_8F7:
						num2 = 131;
						IEnumerator<Foxtable.WinForm.Control> enumerator9 = form3.Controls.GetEnumerator();
						while (enumerator9.MoveNext())
						{
							Foxtable.WinForm.Control control3 = enumerator9.Current;
							IL_916:
							num2 = 132;
							control3.BaseControl.Tag = "Idle";
							IL_92D:
							num2 = 133;
						}
						IL_93C:
						num2 = 134;
						if (enumerator9 != null)
						{
							enumerator9.Dispose();
						}
					}
					IL_94D:
					num2 = 135;
				}
				IL_95C:
				num2 = 136;
				if (enumerator8 != null)
				{
					enumerator8.Dispose();
				}
				IL_96D:
				num2 = 137;
				this.a = 0;
				IL_97A:
				num2 = 138;
				if ((DateTime.Now - this.O.o_O_oo__0.).TotalMinutes <= 5.0)
				{
					goto IL_9C0;
				}
				IL_9A4:
				num2 = 139;
				this.O.o_O_oo__0. = DateTime.Now;
				IL_9B5:
				num2 = 140;
				O00O0_oo_.Ooo_Oo.O0ooO.();
				IL_9C0:
				num2 = 141;
				if (this.c < 0)
				{
					goto IL_A13;
				}
				IL_9CF:
				num2 = 142;
				this.c++;
				IL_9E3:
				num2 = 143;
				if (this.c != 1000)
				{
					goto IL_A13;
				}
				IL_9F6:
				num2 = 144;
				this.c = -1;
				IL_A03:
				num2 = 145;
				O00O0_oo_.O__o00o0.Ooo..o_oO0_0o_0.0.();
				IL_A13:
				num2 = 146;
				if (!(base.ActiveControl is C1DockingTabPage))
				{
					goto IL_A97;
				}
				IL_A26:
				num2 = 147;
				C1DockingTabPage c1DockingTabPage = (C1DockingTabPage)base.ActiveControl;
				IL_A39:
				num2 = 148;
				if (c1DockingTabPage.Controls.Count <= 0 || !c1DockingTabPage.Controls[0].CanFocus)
				{
					goto IL_A94;
				}
				IL_A62:
				num2 = 149;
				if (c1DockingTabPage.Controls[0] is O0_0_oO0)
				{
					goto IL_A94;
				}
				IL_A7C:
				num2 = 150;
				c1DockingTabPage.Controls[0].Select();
				IL_A94:
				c1DockingTabPage = null;
				IL_A97:
				num2 = 152;
				if (!(base.ActiveControl is C1DockingTab))
				{
					goto IL_AFB;
				}
				IL_AAA:
				num2 = 153;
				C1DockingTab c1DockingTab = (C1DockingTab)base.ActiveControl;
				IL_ABD:
				num2 = 154;
				if (c1DockingTab.SelectedTab == null)
				{
					goto IL_AF8;
				}
				IL_ACC:
				num2 = 155;
				if (c1DockingTab.SelectedTab.Controls.Count <= 0)
				{
					goto IL_AF8;
				}
				IL_AE6:
				num2 = 156;
				c1DockingTab.SelectedTab.Select();
				IL_AF8:
				c1DockingTab = null;
				IL_AFB:
				num2 = 158;
				if (System.Windows.Forms.Control.ModifierKeys != Keys.None)
				{
					goto IL_B21;
				}
				IL_B08:
				num2 = 159;
				if (!O00O0_oo_.ooo0.o.)
				{
					goto IL_B21;
				}
				IL_B15:
				num2 = 160;
				O00O0_oo_.ooo0.o. = false;
				IL_B21:
				goto IL_DF7;
				IL_B26:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_DB8:
				goto IL_DEC;
				IL_DBA:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_DCA:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_DBA;
			}
			IL_DEC:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_DF7:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003533 RID: 13619 RVA: 0x00166A64 File Offset: 0x00164C64
		private void <<EMPTY_NAME>>()
		{
			if (OO_00oOO.MainTable != null)
			{
				string a_ = "MainTableChanged_" + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_, null, false, this.OOo0.o., false);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "MainTableChanged", null, false, "项目", false);
			}
		}

		// Token: 0x06003534 RID: 13620 RVA: 0x00166AC0 File Offset: 0x00164CC0
		private void <<EMPTY_NAME>>()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				string a_ = "CurrentTableChanged_" + Conversions.ToString(this.oOo_Oo.0Oooo.().Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_, null, false, this.OOo0.o., false);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "CurrentTableChanged", null, false, "项目", false);
			}
		}

		// Token: 0x06003535 RID: 13621 RVA: 0x00166B1C File Offset: 0x00164D1C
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

		// Token: 0x06003536 RID: 13622 RVA: 0x00166D0C File Offset: 0x00164F0C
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

		// Token: 0x06003537 RID: 13623 RVA: 0x00166D4C File Offset: 0x00164F4C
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

		// Token: 0x06003538 RID: 13624 RVA: 0x00166E60 File Offset: 0x00165060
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
					goto IL_AE;
				}
				IL_0C:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_13:
				num = 4;
				if (this.d == 1)
				{
					goto IL_9D;
				}
				IL_1E:
				num = 6;
				if (this.d != 2)
				{
					goto IL_82;
				}
				IL_29:
				num = 7;
				int num3 = Foxtable.My.b.ooOO_.Oo0o00OO.().Count;
				IL_36:
				num = 8;
				num3 = 92;
				IL_3B:
				num = 9;
				if (num3 <= 60)
				{
					goto IL_4C;
				}
				IL_43:
				num = 10;
				O00O0_oo_.O0_.O_00.(true);
				IL_4C:
				num = 11;
				if (!(num3 >= 90 & !this.O_00_ooO_o_.O.()))
				{
					goto IL_9D;
				}
				IL_63:
				num = 12;
				if (O00O0_oo_.oO_oOoOO0o.O.)
				{
					goto IL_9D;
				}
				IL_6D:
				num = 13;
				Main.O0.oOO00..oOo_Oo.0Oooo.().Enabled = false;
				goto IL_9D;
				IL_82:
				num = 15;
				if (this.d != 4)
				{
					goto IL_9D;
				}
				IL_8E:
				num = 16;
				this.o0_O._oO00_0O.().Enabled = false;
				IL_9D:
				num = 17;
				this.d++;
				IL_AE:
				goto IL_148;
				IL_B3:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_109:
				goto IL_13D;
				IL_10B:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_11B:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_10B;
			}
			IL_13D:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_148:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003539 RID: 13625 RVA: 0x00166FDC File Offset: 0x001651DC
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

		// Token: 0x0600353A RID: 13626 RVA: 0x001671EC File Offset: 0x001653EC
		private void <<EMPTY_NAME>>(object A_0, TabPageCancelEventArgs A_1)
		{
			A_1.Cancel = true;
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeCloseTable", null, false, "项目", false);
		}

		// Token: 0x0600353B RID: 13627 RVA: 0x00167210 File Offset: 0x00165410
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

		// Token: 0x0600353C RID: 13628 RVA: 0x001672D0 File Offset: 0x001654D0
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

		// Token: 0x0600353D RID: 13629 RVA: 0x00167320 File Offset: 0x00165520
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

		// Token: 0x0600353E RID: 13630 RVA: 0x001675C0 File Offset: 0x001657C0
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

		// Token: 0x0600353F RID: 13631 RVA: 0x0016765E File Offset: 0x0016585E
		internal void <<EMPTY_NAME>>(params object[] A_0)
		{
			this.O_00_ooO_o_.O.("(default)", A_0);
		}

		// Token: 0x06003540 RID: 13632 RVA: 0x0016766C File Offset: 0x0016586C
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

		// Token: 0x06003541 RID: 13633 RVA: 0x001676C9 File Offset: 0x001658C9
		internal string <<EMPTY_NAME>>(object A_0)
		{
			return this.oO00_.O.().GetTheme(RuntimeHelpers.GetObjectValue(A_0));
		}

		// Token: 0x06003542 RID: 13634 RVA: 0x001676DC File Offset: 0x001658DC
		internal string <<EMPTY_NAME>>()
		{
			return this.oO00_.O.().Theme;
		}

		// Token: 0x06003543 RID: 13635 RVA: 0x001676EC File Offset: 0x001658EC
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

		// Token: 0x06003544 RID: 13636 RVA: 0x001677BC File Offset: 0x001659BC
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

		// Token: 0x06003545 RID: 13637 RVA: 0x001677EC File Offset: 0x001659EC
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

		// Token: 0x06003546 RID: 13638 RVA: 0x00167DF4 File Offset: 0x00165FF4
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

		// Token: 0x06003547 RID: 13639 RVA: 0x00167ED4 File Offset: 0x001660D4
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

		// Token: 0x0400159D RID: 5533
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400159E RID: 5534
		[CompilerGenerated]
		private C1Ribbon <<EMPTY_NAME>>;

		// Token: 0x0400159F RID: 5535
		[CompilerGenerated]
		private RibbonApplicationMenu <<EMPTY_NAME>>;

		// Token: 0x040015A0 RID: 5536
		[CompilerGenerated]
		private RibbonConfigToolBar <<EMPTY_NAME>>;

		// Token: 0x040015A1 RID: 5537
		[CompilerGenerated]
		private RibbonGroup <<EMPTY_NAME>>;

		// Token: 0x040015A2 RID: 5538
		[CompilerGenerated]
		private C1StatusBar <<EMPTY_NAME>>;

		// Token: 0x040015A3 RID: 5539
		[CompilerGenerated]
		private O_O_o_o_O_o <<EMPTY_NAME>>;

		// Token: 0x040015A4 RID: 5540
		[CompilerGenerated]
		private C1CommandDock <<EMPTY_NAME>>;

		// Token: 0x040015A5 RID: 5541
		[CompilerGenerated]
		private o_o___O___oO <<EMPTY_NAME>>;

		// Token: 0x040015A6 RID: 5542
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040015A7 RID: 5543
		[CompilerGenerated]
		private Ooo0 <<EMPTY_NAME>>;

		// Token: 0x040015A8 RID: 5544
		[CompilerGenerated]
		private C1CommandHolder <<EMPTY_NAME>>;

		// Token: 0x040015A9 RID: 5545
		[CompilerGenerated]
		private ToolTip <<EMPTY_NAME>>;

		// Token: 0x040015AA RID: 5546
		[CompilerGenerated]
		private System.Windows.Forms.Timer <<EMPTY_NAME>>;

		// Token: 0x040015AB RID: 5547
		[CompilerGenerated]
		private RibbonBottomToolBar <<EMPTY_NAME>>;

		// Token: 0x040015AC RID: 5548
		[CompilerGenerated]
		private RibbonTopToolBar <<EMPTY_NAME>>;

		// Token: 0x040015AD RID: 5549
		[CompilerGenerated]
		private System.Windows.Forms.Timer <<EMPTY_NAME>>;

		// Token: 0x040015AE RID: 5550
		[CompilerGenerated]
		private RibbonQat <<EMPTY_NAME>>;

		// Token: 0x040015AF RID: 5551
		[CompilerGenerated]
		private RibbonTab <<EMPTY_NAME>>;

		// Token: 0x040015B0 RID: 5552
		[CompilerGenerated]
		private ImageList <<EMPTY_NAME>>;

		// Token: 0x040015B1 RID: 5553
		[CompilerGenerated]
		private C1ThemeController <<EMPTY_NAME>>;

		// Token: 0x040015B2 RID: 5554
		[CompilerGenerated]
		private RibbonLabel <<EMPTY_NAME>>;

		// Token: 0x040015B3 RID: 5555
		[CompilerGenerated]
		private RibbonProgressBar <<EMPTY_NAME>>;

		// Token: 0x040015B4 RID: 5556
		[CompilerGenerated]
		private RibbonLabel <<EMPTY_NAME>>;

		// Token: 0x040015B5 RID: 5557
		[CompilerGenerated]
		private RibbonLabel <<EMPTY_NAME>>;

		// Token: 0x040015B6 RID: 5558
		internal System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x040015B7 RID: 5559
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040015B8 RID: 5560
		internal DataTable <<EMPTY_NAME>>;

		// Token: 0x040015B9 RID: 5561
		internal int <<EMPTY_NAME>>;

		// Token: 0x040015BA RID: 5562
		internal C1CommandDock <<EMPTY_NAME>>;

		// Token: 0x040015BB RID: 5563
		internal C1CommandDock <<EMPTY_NAME>>;

		// Token: 0x040015BC RID: 5564
		internal C1CommandDock <<EMPTY_NAME>>;

		// Token: 0x040015BD RID: 5565
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x040015BE RID: 5566
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x040015BF RID: 5567
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x040015C0 RID: 5568
		internal DateTime <<EMPTY_NAME>>;

		// Token: 0x040015C1 RID: 5569
		private int <<EMPTY_NAME>>;

		// Token: 0x040015C2 RID: 5570
		private long <<EMPTY_NAME>>;

		// Token: 0x040015C3 RID: 5571
		private bool <<EMPTY_NAME>>;

		// Token: 0x040015C4 RID: 5572
		internal ToolTip <<EMPTY_NAME>>;

		// Token: 0x040015C5 RID: 5573
		[CompilerGenerated]
		private FileSystemWatcher <<EMPTY_NAME>>;

		// Token: 0x040015C6 RID: 5574
		private bool <<EMPTY_NAME>>;

		// Token: 0x040015C7 RID: 5575
		private bool <<EMPTY_NAME>>;

		// Token: 0x040015C8 RID: 5576
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040015C9 RID: 5577
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040015CA RID: 5578
		internal oOo_o_o00OOO <<EMPTY_NAME>>;

		// Token: 0x040015CB RID: 5579
		private ThemeItem <<EMPTY_NAME>>;

		// Token: 0x040015CC RID: 5580
		private bool <<EMPTY_NAME>>;

		// Token: 0x040015CD RID: 5581
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040015CE RID: 5582
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040015CF RID: 5583
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040015D0 RID: 5584
		private bool <<EMPTY_NAME>>;

		// Token: 0x040015D1 RID: 5585
		private string <<EMPTY_NAME>>;

		// Token: 0x040015D2 RID: 5586
		private string <<EMPTY_NAME>>;

		// Token: 0x040015D3 RID: 5587
		private bool <<EMPTY_NAME>>;

		// Token: 0x040015D4 RID: 5588
		private string <<EMPTY_NAME>>;

		// Token: 0x040015D5 RID: 5589
		private int a;

		// Token: 0x040015D6 RID: 5590
		private int b;

		// Token: 0x040015D7 RID: 5591
		private int c;

		// Token: 0x040015D8 RID: 5592
		private StaticLocalInitFlag a;

		// Token: 0x040015D9 RID: 5593
		private int d;

		// Token: 0x040015DA RID: 5594
		private bool a;

		// Token: 0x040015DB RID: 5595
		private int <<EMPTY_NAME>>;
	}
}
