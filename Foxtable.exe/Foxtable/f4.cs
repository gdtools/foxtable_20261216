using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200019F RID: 415
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class f4 : Form
	{
		// Token: 0x06001398 RID: 5016 RVA: 0x00086720 File Offset: 0x00084920
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0O_oO_OO0O.o. != null)
				{
					this.o0O_oO_OO0O.o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x00086760 File Offset: 0x00084960
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o0O_oO_OO0O.o. = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(f4));
			this.o0O0.o_.(new SplitContainer());
			this.o_0O__o._00_0_.(new O_O_o_o_O_o());
			this.o_0O__o._00_0_.(new C1DockingTabPage());
			this.o___._o00Oo0__.(new Ooo0());
			this.o___._o00Oo0__.(new ImageList(this.o0O_oO_OO0O.o.));
			this.O.00_oO0_.(new C1DockingTabPage());
			this.o.o0o_0_.(new Ooo0());
			this.oO_O_0.oo.(new Label());
			this.OoOO.0.(new O_O_o_o_O_o());
			this.o___._o00Oo0__.(new C1DockingTabPage());
			this.OOOo_Oo_0_.0.(new SplitContainer());
			this.o___._o00Oo0__.(new o0oOooOO00o0());
			this.o_O_o.O.(new C1Button());
			this.o0___0O.0Oo0.(new C1Button());
			this.o.0O0_.(new Panel());
			this.Oo___o.ooo_o.(new Label());
			this.O0_O.00OO.(new Panel());
			this.o.o0o_0_.(new Label());
			this.O0.oO0.(new Panel());
			this.o0o_O.o.(new Label());
			this.O0._o_0O.(new Label());
			this.OOO.000o0O.(new C1Button());
			this.o00_.OOoo.(new C1Button());
			this.o_oooO00_._.(new C1Button());
			this.O0.o___Oo0___.(new C1Button());
			this.o.__ooOO_.(new C1Button());
			this.Oo00oo_._o0.(new C1Button());
			this.oO_O.oo.(new C1Button());
			this.o_0.O.(new C1Button());
			this.OOOo_Oo_0_.0.(new C1TextBox());
			this.o.o_00oo0.(new C1DockingTabPage());
			this.o.0O0_.(new RadioButton());
			this.o0O0.o_.(new RadioButton());
			this.OOOo_Oo_0_.0.(new RadioButton());
			this.o0O0.o_.(new C1TextBox());
			this.O00O._o0oOOo.(new C1Button());
			this.o_00_.Oo000_0.(new C1Button());
			this.O0_.oO_O0_.(new C1Button());
			this.o_O_._O.(new C1Button());
			this.o.o0o_0_.(new o0oOooOO00o0());
			this.OOOo_Oo_0_.0.(new ToolTip(this.o0O_oO_OO0O.o.));
			this.oO_o0.0_o0oO0o.(new ContextMenuStrip(this.o0O_oO_OO0O.o.));
			this.OOO__o00.0.(new ToolStripMenuItem());
			this.o0oo.O.(new ToolStripMenuItem());
			this.o0oo.O.(new ContextMenuStrip(this.o0O_oO_OO0O.o.));
			this.O.0Oo_o0.(new ToolStripMenuItem());
			this.oO_O_0.oo.(new ToolStripMenuItem());
			this.O_.Oo0O__o0oO.(new ContextMenuStrip(this.o0O_oO_OO0O.o.));
			this.oO_o0.0_o0oO0o.(new ToolStripMenuItem());
			this.oO0.O_0OoO_o.(new ToolStripMenuItem());
			this.O0.oO0.(new ToolStripSeparator());
			this.Oo___o.ooo_o.(new ToolStripMenuItem());
			this.OOOo_Oo_0_.0.(new System.Windows.Forms.Timer(this.o0O_oO_OO0O.o.));
			this.O0_O.00OO.(new ContextMenuStrip(this.o0O_oO_OO0O.o.));
			this.OO0o0O0_.o_.(new ToolStripMenuItem());
			this.OOO_O0._O.(new ToolStripMenuItem());
			this.O0.oO0.(new ContextMenuStrip(this.o0O_oO_OO0O.o.));
			this.o.o0_00O0OOo0O.(new ToolStripMenuItem());
			this.O___.0o_oO.(new ToolStripMenuItem());
			this.o._Oo0ooO.(new ToolStripMenuItem());
			this.ooOOO_O__O._.().Panel1.SuspendLayout();
			this.ooOOO_O__O._.().Panel2.SuspendLayout();
			this.ooOOO_O__O._.().SuspendLayout();
			((ISupportInitialize)this.oO0o0o.O_0o.()).BeginInit();
			this.oO0o0o.O_0o.().SuspendLayout();
			this.Oo_.oOoo00_.().SuspendLayout();
			((ISupportInitialize)this.oO0o0o.O_0o.()).BeginInit();
			this.OOo__0O.__.().SuspendLayout();
			((ISupportInitialize)this.Oo_.oOoo00_.()).BeginInit();
			((ISupportInitialize)this.Oo_.oOoo00_.()).BeginInit();
			this.Oo_.oOoo00_.().SuspendLayout();
			this.OO0_o__._0.().SuspendLayout();
			this.o._o0O_oO.().Panel1.SuspendLayout();
			this.o._o0O_oO.().Panel2.SuspendLayout();
			this.o._o0O_oO.().SuspendLayout();
			((ISupportInitialize)this.Oo_.oOoo00_.()).BeginInit();
			((ISupportInitialize)this.ooo__0O00o0_.o.()).BeginInit();
			((ISupportInitialize)this.o_.OO_o__0O.()).BeginInit();
			this.o._o0O_oO.().SuspendLayout();
			this.O0._0O0__O.().SuspendLayout();
			this.ooOOO_O__O._.().SuspendLayout();
			((ISupportInitialize)this.OoO0OO0.o0Oo_O.()).BeginInit();
			((ISupportInitialize)this.oo__.0O_oO.()).BeginInit();
			((ISupportInitialize)this.OOOoo.0oo__o0_.()).BeginInit();
			((ISupportInitialize)this.OOo_0oo__0.O_O.()).BeginInit();
			((ISupportInitialize)this.oo._OOOOO_oo__.()).BeginInit();
			((ISupportInitialize)this.OOO0OO0.O.()).BeginInit();
			((ISupportInitialize)this.Oo.0OOO.()).BeginInit();
			((ISupportInitialize)this.oo0O.oOoO00__O.()).BeginInit();
			this.oO0o0o.O_0o.().SuspendLayout();
			((ISupportInitialize)this.oO0o0o.O_0o.()).BeginInit();
			this.oo.0O0O0_0.().SuspendLayout();
			this.Oooo.__00_O0O_.().SuspendLayout();
			this.O.0O_00O.().SuspendLayout();
			this.O0__o_0_o._.().SuspendLayout();
			this.o__oOoo.0.().SuspendLayout();
			base.SuspendLayout();
			this.ooOOO_O__O._.().Dock = DockStyle.Fill;
			this.ooOOO_O__O._.().Location = new Point(0, 0);
			this.ooOOO_O__O._.().Name = "SplitContainer1";
			this.ooOOO_O__O._.().Panel1.Controls.Add(this.oO0o0o.O_0o.());
			this.ooOOO_O__O._.().Panel2.Controls.Add(this.o0_O000O0.OO00.());
			this.ooOOO_O__O._.().Panel2.Controls.Add(this.Oo_.oOoo00_.());
			this.ooOOO_O__O._.().Size = new Size(825, 555);
			this.ooOOO_O__O._.().SplitterDistance = 193;
			this.ooOOO_O__O._.().TabIndex = 0;
			this.oO0o0o.O_0o.().Controls.Add(this.Oo_.oOoo00_.());
			this.oO0o0o.O_0o.().Controls.Add(this.OOo__0O.__.());
			this.oO0o0o.O_0o.().Dock = DockStyle.Fill;
			this.oO0o0o.O_0o.().Font = new Font("宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.oO0o0o.O_0o.().ImageList = this.o0_O000O0.OO00.();
			this.oO0o0o.O_0o.().Location = new Point(0, 0);
			this.oO0o0o.O_0o.().Name = "C1DockingTab1";
			this.oO0o0o.O_0o.().Size = new Size(193, 555);
			this.oO0o0o.O_0o.().TabIndex = 0;
			this.oO0o0o.O_0o.().TabsCanFocus = false;
			this.oO0o0o.O_0o.().TabsSpacing = 5;
			this.oO0o0o.O_0o.().TabStyle = TabStyleEnum.Office2007;
			this.oO0o0o.O_0o.().VisualStyle = C1.Win.C1Command.VisualStyle.Office2007Blue;
			this.oO0o0o.O_0o.().VisualStyleBase = C1.Win.C1Command.VisualStyle.Office2007Blue;
			this.Oo_.oOoo00_.().Controls.Add(this.oO0o0o.O_0o.());
			this.Oo_.oOoo00_.().ImageIndex = 3;
			this.Oo_.oOoo00_.().Location = new Point(1, 25);
			this.Oo_.oOoo00_.().Name = "C1DockingTabPage2";
			this.Oo_.oOoo00_.().Size = new Size(191, 529);
			this.Oo_.oOoo00_.().TabIndex = 0;
			this.Oo_.oOoo00_.().Text = "好友";
			this.oO0o0o.O_0o.().AutoScrollMinSize = new Size(0, 20);
			this.oO0o0o.O_0o.().BackColor = Color.FromArgb(239, 246, 253);
			this.oO0o0o.O_0o.().Dock = DockStyle.Fill;
			this.oO0o0o.O_0o.().ImageList = this.o0_O000O0.OO00.();
			this.oO0o0o.O_0o.().Location = new Point(0, 0);
			this.oO0o0o.O_0o.().Name = "c1UserGroups";
			this.oO0o0o.O_0o.().Padding = new Padding(5, 15, 5, 5);
			this.oO0o0o.O_0o.().PageOffset = 5;
			this.oO0o0o.O_0o.().PagePadding = new Padding(10);
			this.oO0o0o.O_0o.().Size = new Size(191, 529);
			this.oO0o0o.O_0o.().TabIndex = 0;
			this.oO0o0o.O_0o.().VisualStyle = C1.Win.C1Command.VisualStyle.Custom;
			this.oO0o0o.O_0o.().VisualStyleBase = C1.Win.C1Command.VisualStyle.Office2010Blue;
			this.o0_O000O0.OO00.().ImageStream = (ImageListStreamer)componentResourceManager.GetObject("ImageList1.ImageStream");
			this.o0_O000O0.OO00.().TransparentColor = Color.Transparent;
			this.o0_O000O0.OO00.().Images.SetKeyName(0, "online");
			this.o0_O000O0.OO00.().Images.SetKeyName(1, "offline");
			this.o0_O000O0.OO00.().Images.SetKeyName(2, "talk.png");
			this.o0_O000O0.OO00.().Images.SetKeyName(3, "Users");
			this.o0_O000O0.OO00.().Images.SetKeyName(4, "history");
			this.o0_O000O0.OO00.().Images.SetKeyName(5, "font");
			this.o0_O000O0.OO00.().Images.SetKeyName(6, "face");
			this.o0_O000O0.OO00.().Images.SetKeyName(7, "file");
			this.o0_O000O0.OO00.().Images.SetKeyName(8, "color");
			this.o0_O000O0.OO00.().Images.SetKeyName(9, "Meeting");
			this.o0_O000O0.OO00.().Images.SetKeyName(10, "group");
			this.o0_O000O0.OO00.().Images.SetKeyName(11, "online2");
			this.o0_O000O0.OO00.().Images.SetKeyName(12, "offline2");
			this.o0_O000O0.OO00.().Images.SetKeyName(13, "meeting2");
			this.o0_O000O0.OO00.().Images.SetKeyName(14, "capture");
			this.o0_O000O0.OO00.().Images.SetKeyName(15, "Setting");
			this.o0_O000O0.OO00.().Images.SetKeyName(16, "upload");
			this.o0_O000O0.OO00.().Images.SetKeyName(17, "Cancel");
			this.o0_O000O0.OO00.().Images.SetKeyName(18, "info");
			this.o0_O000O0.OO00.().Images.SetKeyName(19, "ok");
			this.o0_O000O0.OO00.().Images.SetKeyName(20, "WeChat");
			this.OOo__0O.__.().Controls.Add(this.Oo_.oOoo00_.());
			this.OOo__0O.__.().ImageIndex = 9;
			this.OOo__0O.__.().Location = new Point(1, 25);
			this.OOo__0O.__.().Name = "C1DockingTabPage1";
			this.OOo__0O.__.().Size = new Size(191, 529);
			this.OOo__0O.__.().TabIndex = 2;
			this.OOo__0O.__.().TabVisible = false;
			this.OOo__0O.__.().Text = "会议";
			this.Oo_.oOoo00_.().AutoScrollMinSize = new Size(0, 20);
			this.Oo_.oOoo00_.().Dock = DockStyle.Fill;
			this.Oo_.oOoo00_.().ImageList = this.o0_O000O0.OO00.();
			this.Oo_.oOoo00_.().Location = new Point(0, 0);
			this.Oo_.oOoo00_.().Name = "c1Meetings";
			this.Oo_.oOoo00_.().Padding = new Padding(5, 15, 5, 5);
			this.Oo_.oOoo00_.().PageOffset = 5;
			this.Oo_.oOoo00_.().PagePadding = new Padding(10);
			this.Oo_.oOoo00_.().Size = new Size(191, 529);
			this.Oo_.oOoo00_.().TabIndex = 0;
			this.Oo_.oOoo00_.().VisualStyle = C1.Win.C1Command.VisualStyle.Office2010Blue;
			this.Oo_.oOoo00_.().VisualStyleBase = C1.Win.C1Command.VisualStyle.Office2010Blue;
			this.o0_O000O0.OO00.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.o0_O000O0.OO00.().BackColor = Color.FromArgb(187, 206, 230);
			this.o0_O000O0.OO00.().ImageKey = "Setting";
			this.o0_O000O0.OO00.().ImageList = this.o0_O000O0.OO00.();
			this.o0_O000O0.OO00.().Location = new Point(600, 2);
			this.o0_O000O0.OO00.().Name = "lblSetting";
			this.o0_O000O0.OO00.().Size = new Size(18, 18);
			this.o0_O000O0.OO00.().TabIndex = 1;
			this.Oo_.oOoo00_.().Controls.Add(this.OO0_o__._0.());
			this.Oo_.oOoo00_.().Controls.Add(this.oO0o0o.O_0o.());
			this.Oo_.oOoo00_.().Dock = DockStyle.Fill;
			this.Oo_.oOoo00_.().Font = new Font("宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.Oo_.oOoo00_.().ImageList = this.o0_O000O0.OO00.();
			this.Oo_.oOoo00_.().Location = new Point(0, 0);
			this.Oo_.oOoo00_.().Name = "C1DockingTab2";
			this.Oo_.oOoo00_.().Size = new Size(628, 555);
			this.Oo_.oOoo00_.().TabIndex = 0;
			this.Oo_.oOoo00_.().TabsCanFocus = false;
			this.Oo_.oOoo00_.().TabsSpacing = 5;
			this.Oo_.oOoo00_.().TabStyle = TabStyleEnum.Office2010;
			this.Oo_.oOoo00_.().VisualStyle = C1.Win.C1Command.VisualStyle.Office2010Blue;
			this.Oo_.oOoo00_.().VisualStyleBase = C1.Win.C1Command.VisualStyle.Office2010Blue;
			this.OO0_o__._0.().Controls.Add(this.o._o0O_oO.());
			this.OO0_o__._0.().ImageIndex = 2;
			this.OO0_o__._0.().Location = new Point(1, 25);
			this.OO0_o__._0.().Name = "C1DockingTabPage3";
			this.OO0_o__._0.().Size = new Size(626, 529);
			this.OO0_o__._0.().TabIndex = 0;
			this.OO0_o__._0.().Text = "会话";
			this.o._o0O_oO.().BackColor = Color.FromArgb(239, 246, 253);
			this.o._o0O_oO.().Dock = DockStyle.Fill;
			this.o._o0O_oO.().Location = new Point(0, 0);
			this.o._o0O_oO.().Name = "SplitContainer2";
			this.o._o0O_oO.().Orientation = Orientation.Horizontal;
			this.o._o0O_oO.().Panel1.Controls.Add(this.Oo_.oOoo00_.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.ooo__0O00o0_.o.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.o_.OO_o__0O.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.o._o0O_oO.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.O0._0O0__O.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.ooOOO_O__O._.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.OoO0OO0.o0Oo_O.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.oo__.0O_oO.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.OOOoo.0oo__o0_.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.OOo_0oo__0.O_O.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.oo._OOOOO_oo__.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.OOO0OO0.O.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.Oo.0OOO.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.oo0O.oOoO00__O.());
			this.o._o0O_oO.().Panel2.Controls.Add(this.OOO00____oo.O.());
			this.o._o0O_oO.().Size = new Size(626, 529);
			this.o._o0O_oO.().SplitterDistance = 386;
			this.o._o0O_oO.().TabIndex = 5;
			this.Oo_.oOoo00_.().AllowEditing = false;
			this.Oo_.oOoo00_.().AutoClipboard = true;
			this.Oo_.oOoo00_.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.None;
			this.Oo_.oOoo00_.().ColumnInfo = "2,0,0,0,0,90,Columns:";
			this.Oo_.oOoo00_.().Dock = DockStyle.Fill;
			this.Oo_.oOoo00_.().ExtendLastCol = true;
			this.Oo_.oOoo00_.().FocusRect = FocusRectEnum.None;
			this.Oo_.oOoo00_.().Font = new Font("宋体", 9f);
			this.Oo_.oOoo00_.().HighLight = HighLightEnum.WithFocus;
			this.Oo_.oOoo00_.().Location = new Point(0, 0);
			this.Oo_.oOoo00_.().Margin = new Padding(8, 3, 3, 3);
			this.Oo_.oOoo00_.().Name = "gridChat";
			this.Oo_.oOoo00_.().Rows.Count = 0;
			this.Oo_.oOoo00_.().Rows.DefaultSize = 18;
			this.Oo_.oOoo00_.().Rows.Fixed = 0;
			this.Oo_.oOoo00_.().Size = new Size(626, 386);
			this.Oo_.oOoo00_.().StyleInfo = componentResourceManager.GetString("gridChat.StyleInfo");
			this.Oo_.oOoo00_.().TabIndex = 0;
			this.Oo_.oOoo00_.().VisualStyle = C1.Win.C1FlexGrid.VisualStyle.Office2007Blue;
			this.ooo__0O00o0_.o.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.ooo__0O00o0_.o.().Location = new Point(243, 112);
			this.ooo__0O00o0_.o.().Name = "btnCapture2";
			this.ooo__0O00o0_.o.().Size = new Size(18, 23);
			this.ooo__0O00o0_.o.().TabIndex = 12;
			this.ooo__0O00o0_.o.().Text = "∨";
			this.ooo__0O00o0_.o.().TextAlign = ContentAlignment.BottomCenter;
			this.ooo__0O00o0_.o.().UseVisualStyleBackColor = true;
			this.ooo__0O00o0_.o.().VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2010Blue;
			this.o_.OO_o__0O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.o_.OO_o__0O.().Enabled = false;
			this.o_.OO_o__0O.().Location = new Point(604, 112);
			this.o_.OO_o__0O.().Name = "btnSend2";
			this.o_.OO_o__0O.().Size = new Size(18, 23);
			this.o_.OO_o__0O.().TabIndex = 11;
			this.o_.OO_o__0O.().Text = "∨";
			this.o_.OO_o__0O.().TextAlign = ContentAlignment.BottomCenter;
			this.o_.OO_o__0O.().UseVisualStyleBackColor = true;
			this.o_.OO_o__0O.().VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2010Blue;
			this.o._o0O_oO.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.o._o0O_oO.().BackColor = Color.Transparent;
			this.o._o0O_oO.().Controls.Add(this.o0O0.0oOo.());
			this.o._o0O_oO.().Location = new Point(350, 57);
			this.o._o0O_oO.().Name = "panelResend";
			this.o._o0O_oO.().Size = new Size(35, 22);
			this.o._o0O_oO.().TabIndex = 10;
			this.o._o0O_oO.().Visible = false;
			this.o0O0.0oOo.().AutoSize = true;
			this.o0O0.0oOo.().Cursor = Cursors.Hand;
			this.o0O0.0oOo.().ForeColor = Color.CornflowerBlue;
			this.o0O0.0oOo.().Location = new Point(0, 9);
			this.o0O0.0oOo.().Name = "lblResend";
			this.o0O0.0oOo.().Size = new Size(29, 12);
			this.o0O0.0oOo.().TabIndex = 0;
			this.o0O0.0oOo.().Text = "重发";
			this.O0._0O0__O.().BackColor = Color.Transparent;
			this.O0._0O0__O.().Controls.Add(this.Oooo.__00_O0O_.());
			this.O0._0O0__O.().Location = new Point(255, 58);
			this.O0._0O0__O.().Name = "panelOfflineFiles";
			this.O0._0O0__O.().Size = new Size(45, 22);
			this.O0._0O0__O.().TabIndex = 9;
			this.O0._0O0__O.().Visible = false;
			this.Oooo.__00_O0O_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.Oooo.__00_O0O_.().AutoSize = true;
			this.Oooo.__00_O0O_.().Cursor = Cursors.Hand;
			this.Oooo.__00_O0O_.().ForeColor = Color.CornflowerBlue;
			this.Oooo.__00_O0O_.().Location = new Point(0, 9);
			this.Oooo.__00_O0O_.().Name = "lblRemoteFile";
			this.Oooo.__00_O0O_.().Size = new Size(29, 12);
			this.Oooo.__00_O0O_.().TabIndex = 0;
			this.Oooo.__00_O0O_.().Text = "下载";
			this.ooOOO_O__O._.().BackColor = Color.Transparent;
			this.ooOOO_O__O._.().Controls.Add(this.OO.00.());
			this.ooOOO_O__O._.().Controls.Add(this.o0_O.0_0OO_o_.());
			this.ooOOO_O__O._.().Location = new Point(100, 36);
			this.ooOOO_O__O._.().Name = "panelLocalFile";
			this.ooOOO_O__O._.().Size = new Size(116, 22);
			this.ooOOO_O__O._.().TabIndex = 1;
			this.ooOOO_O__O._.().Visible = false;
			this.OO.00.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.OO.00.().AutoSize = true;
			this.OO.00.().Cursor = Cursors.Hand;
			this.OO.00.().ForeColor = Color.CornflowerBlue;
			this.OO.00.().Location = new Point(40, 9);
			this.OO.00.().Name = "lblOpenFolder";
			this.OO.00.().Size = new Size(65, 12);
			this.OO.00.().TabIndex = 1;
			this.OO.00.().Text = "打开文件夹";
			this.o0_O.0_0OO_o_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.o0_O.0_0OO_o_.().AutoSize = true;
			this.o0_O.0_0OO_o_.().Cursor = Cursors.Hand;
			this.o0_O.0_0OO_o_.().ForeColor = Color.CornflowerBlue;
			this.o0_O.0_0OO_o_.().Location = new Point(0, 9);
			this.o0_O.0_0OO_o_.().Name = "lblOpenFile";
			this.o0_O.0_0OO_o_.().Size = new Size(29, 12);
			this.o0_O.0_0OO_o_.().TabIndex = 0;
			this.o0_O.0_0OO_o_.().Text = "打开";
			this.OoO0OO0.o0Oo_O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.OoO0OO0.o0Oo_O.().Enabled = false;
			this.OoO0OO0.o0Oo_O.().ImageKey = "capture";
			this.OoO0OO0.o0Oo_O.().ImageList = this.o0_O000O0.OO00.();
			this.OoO0OO0.o0Oo_O.().Location = new Point(209, 112);
			this.OoO0OO0.o0Oo_O.().Name = "btnCapture";
			this.OoO0OO0.o0Oo_O.().Size = new Size(35, 23);
			this.OoO0OO0.o0Oo_O.().TabIndex = 6;
			this.OOO00____oo.O.().SetToolTip(this.OoO0OO0.o0Oo_O.(), "截图(Ctrl+Shift+O)");
			this.OoO0OO0.o0Oo_O.().UseVisualStyleBackColor = true;
			this.OoO0OO0.o0Oo_O.().VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2010Blue;
			this.oo__.0O_oO.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oo__.0O_oO.().ImageIndex = 9;
			this.oo__.0O_oO.().ImageList = this.o0_O000O0.OO00.();
			this.oo__.0O_oO.().Location = new Point(86, 112);
			this.oo__.0O_oO.().Name = "btnMeeting";
			this.oo__.0O_oO.().Size = new Size(35, 23);
			this.oo__.0O_oO.().TabIndex = 2;
			this.OOO00____oo.O.().SetToolTip(this.oo__.0O_oO.(), "召开会议");
			this.oo__.0O_oO.().UseVisualStyleBackColor = true;
			this.oo__.0O_oO.().VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2010Blue;
			this.OOOoo.0oo__o0_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.OOOoo.0oo__o0_.().ImageKey = "color";
			this.OOOoo.0oo__o0_.().ImageList = this.o0_O000O0.OO00.();
			this.OOOoo.0oo__o0_.().Location = new Point(45, 112);
			this.OOOoo.0oo__o0_.().Name = "btnColor";
			this.OOOoo.0oo__o0_.().Size = new Size(35, 23);
			this.OOOoo.0oo__o0_.().TabIndex = 1;
			this.OOO00____oo.O.().SetToolTip(this.OOOoo.0oo__o0_.(), "选择颜色");
			this.OOOoo.0oo__o0_.().UseVisualStyleBackColor = true;
			this.OOOoo.0oo__o0_.().VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2010Blue;
			this.OOo_0oo__0.O_O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.OOo_0oo__0.O_O.().Enabled = false;
			this.OOo_0oo__0.O_O.().ImageKey = "upload";
			this.OOo_0oo__0.O_O.().ImageList = this.o0_O000O0.OO00.();
			this.OOo_0oo__0.O_O.().Location = new Point(168, 112);
			this.OOo_0oo__0.O_O.().Name = "btnFile";
			this.OOo_0oo__0.O_O.().Size = new Size(35, 23);
			this.OOo_0oo__0.O_O.().TabIndex = 5;
			this.OOO00____oo.O.().SetToolTip(this.OOo_0oo__0.O_O.(), "发送文件");
			this.OOo_0oo__0.O_O.().UseVisualStyleBackColor = true;
			this.OOo_0oo__0.O_O.().VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2010Blue;
			this.oo._OOOOO_oo__.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.oo._OOOOO_oo__.().Enabled = false;
			this.oo._OOOOO_oo__.().Location = new Point(447, 112);
			this.oo._OOOOO_oo__.().Name = "btnCloseChat";
			this.oo._OOOOO_oo__.().Size = new Size(76, 23);
			this.oo._OOOOO_oo__.().TabIndex = 7;
			this.oo._OOOOO_oo__.().Text = "关闭会话";
			this.oo._OOOOO_oo__.().UseVisualStyleBackColor = true;
			this.oo._OOOOO_oo__.().VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2010Blue;
			this.OOO0OO0.O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.OOO0OO0.O.().Enabled = false;
			this.OOO0OO0.O.().ImageKey = "face";
			this.OOO0OO0.O.().ImageList = this.o0_O000O0.OO00.();
			this.OOO0OO0.O.().Location = new Point(127, 112);
			this.OOO0OO0.O.().Name = "btnFace";
			this.OOO0OO0.O.().Size = new Size(35, 23);
			this.OOO0OO0.O.().TabIndex = 6;
			this.OOO00____oo.O.().SetToolTip(this.OOO0OO0.O.(), "发送表情");
			this.OOO0OO0.O.().UseVisualStyleBackColor = true;
			this.OOO0OO0.O.().VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2010Blue;
			this.Oo.0OOO.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.Oo.0OOO.().ImageKey = "font";
			this.Oo.0OOO.().ImageList = this.o0_O000O0.OO00.();
			this.Oo.0OOO.().Location = new Point(4, 112);
			this.Oo.0OOO.().Name = "btnFont";
			this.Oo.0OOO.().Size = new Size(35, 23);
			this.Oo.0OOO.().TabIndex = 0;
			this.OOO00____oo.O.().SetToolTip(this.Oo.0OOO.(), "选择字体");
			this.Oo.0OOO.().UseVisualStyleBackColor = true;
			this.Oo.0OOO.().VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2010Blue;
			this.oo0O.oOoO00__O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.oo0O.oOoO00__O.().Enabled = false;
			this.oo0O.oOoO00__O.().Location = new Point(529, 112);
			this.oo0O.oOoO00__O.().Name = "btnSend";
			this.oo0O.oOoO00__O.().Size = new Size(76, 23);
			this.oo0O.oOoO00__O.().TabIndex = 8;
			this.oo0O.oOoO00__O.().Text = "发送(&S)";
			this.oo0O.oOoO00__O.().UseVisualStyleBackColor = true;
			this.oo0O.oOoO00__O.().VisualStyleBaseStyle = C1.Win.C1Input.VisualStyle.Office2010Blue;
			this.OOO00____oo.O.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.OOO00____oo.O.().Enabled = false;
			this.OOO00____oo.O.().Font = new Font("宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.OOO00____oo.O.().Location = new Point(0, 3);
			this.OOO00____oo.O.().Multiline = true;
			this.OOO00____oo.O.().Name = "txtSender";
			this.OOO00____oo.O.().Size = new Size(625, 103);
			this.OOO00____oo.O.().TabIndex = 0;
			this.oO0o0o.O_0o.().Controls.Add(this.ooOOO_O__O._.());
			this.oO0o0o.O_0o.().Controls.Add(this.o._o0O_oO.());
			this.oO0o0o.O_0o.().Controls.Add(this.O0._0O0__O.());
			this.oO0o0o.O_0o.().Controls.Add(this.O_.o_.());
			this.oO0o0o.O_0o.().Controls.Add(this.oO.__o.());
			this.oO0o0o.O_0o.().Controls.Add(this.oo_.O0.());
			this.oO0o0o.O_0o.().Controls.Add(this.O0__OO0OO._.());
			this.oO0o0o.O_0o.().Controls.Add(this.o.OOoo__.());
			this.oO0o0o.O_0o.().Controls.Add(this.oO0o0o.O_0o.());
			this.oO0o0o.O_0o.().ImageIndex = 4;
			this.oO0o0o.O_0o.().Location = new Point(1, 25);
			this.oO0o0o.O_0o.().Name = "C1DockingTabPage4";
			this.oO0o0o.O_0o.().Size = new Size(626, 529);
			this.oO0o0o.O_0o.().TabIndex = 1;
			this.oO0o0o.O_0o.().Text = "记录";
			this.ooOOO_O__O._.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.ooOOO_O__O._.().AutoSize = true;
			this.ooOOO_O__O._.().BackColor = Color.Transparent;
			this.ooOOO_O__O._.().Location = new Point(109, 506);
			this.ooOOO_O__O._.().Name = "rdoFiles";
			this.ooOOO_O__O._.().Size = new Size(47, 16);
			this.ooOOO_O__O._.().TabIndex = 14;
			this.ooOOO_O__O._.().Text = "文件";
			this.ooOOO_O__O._.().UseVisualStyleBackColor = false;
			this.o._o0O_oO.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.o._o0O_oO.().AutoSize = true;
			this.o._o0O_oO.().BackColor = Color.Transparent;
			this.o._o0O_oO.().Location = new Point(56, 506);
			this.o._o0O_oO.().Name = "rdoPicture";
			this.o._o0O_oO.().Size = new Size(47, 16);
			this.o._o0O_oO.().TabIndex = 13;
			this.o._o0O_oO.().Text = "图片";
			this.o._o0O_oO.().UseVisualStyleBackColor = false;
			this.O0._0O0__O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.O0._0O0__O.().AutoSize = true;
			this.O0._0O0__O.().BackColor = Color.Transparent;
			this.O0._0O0__O.().Checked = true;
			this.O0._0O0__O.().Location = new Point(3, 506);
			this.O0._0O0__O.().Name = "rdoAll";
			this.O0._0O0__O.().Size = new Size(47, 16);
			this.O0._0O0__O.().TabIndex = 12;
			this.O0._0O0__O.().TabStop = true;
			this.O0._0O0__O.().Text = "全部";
			this.O0._0O0__O.().UseVisualStyleBackColor = false;
			this.O_.o_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.O_.o_.().Location = new Point(520, 502);
			this.O_.o_.().Name = "txtPages";
			this.O_.o_.().Size = new Size(65, 21);
			this.O_.o_.().TabIndex = 11;
			this.O_.o_.().TextAlign = HorizontalAlignment.Center;
			this.oO.__o.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.oO.__o.().FlatAppearance.BorderSize = 0;
			this.oO.__o.().FlatStyle = FlatStyle.Flat;
			this.oO.__o.().Location = new Point(491, 506);
			this.oO.__o.().Name = "btnFirst";
			this.oO.__o.().Size = new Size(11, 12);
			this.oO.__o.().TabIndex = 7;
			this.oO.__o.().UseVisualStyleBackColor = false;
			this.oo_.O0.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.oo_.O0.().FlatAppearance.BorderSize = 0;
			this.oo_.O0.().FlatStyle = FlatStyle.Flat;
			this.oo_.O0.().Location = new Point(590, 506);
			this.oo_.O0.().Name = "btnNext";
			this.oo_.O0.().Size = new Size(8, 12);
			this.oo_.O0.().TabIndex = 10;
			this.oo_.O0.().UseVisualStyleBackColor = false;
			this.O0__OO0OO._.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.O0__OO0OO._.().FlatAppearance.BorderSize = 0;
			this.O0__OO0OO._.().FlatStyle = FlatStyle.Flat;
			this.O0__OO0OO._.().Location = new Point(507, 506);
			this.O0__OO0OO._.().Name = "btnPrev";
			this.O0__OO0OO._.().Size = new Size(8, 12);
			this.O0__OO0OO._.().TabIndex = 9;
			this.O0__OO0OO._.().UseVisualStyleBackColor = false;
			this.o.OOoo__.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.o.OOoo__.().FlatAppearance.BorderSize = 0;
			this.o.OOoo__.().FlatStyle = FlatStyle.Flat;
			this.o.OOoo__.().Location = new Point(603, 506);
			this.o.OOoo__.().Name = "btnLast";
			this.o.OOoo__.().Size = new Size(11, 12);
			this.o.OOoo__.().TabIndex = 8;
			this.o.OOoo__.().UseVisualStyleBackColor = false;
			this.oO0o0o.O_0o.().AllowEditing = false;
			this.oO0o0o.O_0o.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.oO0o0o.O_0o.().AutoClipboard = true;
			this.oO0o0o.O_0o.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.None;
			this.oO0o0o.O_0o.().ColumnInfo = "2,0,0,0,0,90,Columns:";
			this.oO0o0o.O_0o.().ExtendLastCol = true;
			this.oO0o0o.O_0o.().FocusRect = FocusRectEnum.None;
			this.oO0o0o.O_0o.().Font = new Font("宋体", 9f);
			this.oO0o0o.O_0o.().HighLight = HighLightEnum.WithFocus;
			this.oO0o0o.O_0o.().Location = new Point(0, 0);
			this.oO0o0o.O_0o.().Name = "gridHistory";
			this.oO0o0o.O_0o.().Rows.Count = 0;
			this.oO0o0o.O_0o.().Rows.DefaultSize = 18;
			this.oO0o0o.O_0o.().Rows.Fixed = 0;
			this.oO0o0o.O_0o.().Size = new Size(624, 496);
			this.oO0o0o.O_0o.().StyleInfo = componentResourceManager.GetString("gridHistory.StyleInfo");
			this.oO0o0o.O_0o.().TabIndex = 0;
			this.oO0o0o.O_0o.().VisualStyle = C1.Win.C1FlexGrid.VisualStyle.Office2007Blue;
			this.oo.0O0O0_0.().Items.AddRange(new ToolStripItem[]
			{
				this.OO.oooo_0__.(),
				this.o00oO._00.()
			});
			this.oo.0O0O0_0.().Name = "ContextMenuStrip1";
			this.oo.0O0O0_0.().Size = new Size(134, 48);
			this.OO.oooo_0__.().Name = "menuMyFont";
			this.OO.oooo_0__.().Size = new Size(133, 22);
			this.OO.oooo_0__.().Text = "我方字体...";
			this.o00oO._00.().Name = "menuBudyFont";
			this.o00oO._00.().Size = new Size(133, 22);
			this.o00oO._00.().Text = "对方字体...";
			this.Oooo.__00_O0O_.().Items.AddRange(new ToolStripItem[]
			{
				this.ooo0.0oo.(),
				this.oO.0_Oo.()
			});
			this.Oooo.__00_O0O_.().Name = "ContextMenuStrip1";
			this.Oooo.__00_O0O_.().Size = new Size(134, 48);
			this.ooo0.0oo.().Name = "menuMyColor";
			this.ooo0.0oo.().Size = new Size(133, 22);
			this.ooo0.0oo.().Text = "我方颜色...";
			this.oO.0_Oo.().Name = "MenuBudyColor";
			this.oO.0_Oo.().Size = new Size(133, 22);
			this.oO.0_Oo.().Text = "对方颜色...";
			this.O.0O_00O.().Items.AddRange(new ToolStripItem[]
			{
				this.OoO_0o._O.(),
				this.O0__o_0_o._.(),
				this.o__oOoo.0.(),
				this.oO.o_.()
			});
			this.O.0O_00O.().Name = "ContextMenuStrip1";
			this.O.0O_00O.().Size = new Size(146, 76);
			this.OoO_0o._O.().Name = "MenuFinishMeeting";
			this.OoO_0o._O.().Size = new Size(145, 22);
			this.OoO_0o._O.().Text = "结束此会议...";
			this.O0__o_0_o._.().Name = "MenuSelectMeetingUser";
			this.O0__o_0_o._.().Size = new Size(145, 22);
			this.O0__o_0_o._.().Text = "重选与会者...";
			this.o__oOoo.0.().Name = "menuSeparator";
			this.o__oOoo.0.().Size = new Size(142, 6);
			this.oO.o_.().Name = "menuChangePassword";
			this.oO.o_.().Size = new Size(145, 22);
			this.oO.o_.().Text = "修改密码...";
			this.OOO00____oo.O.().Enabled = true;
			this.OOO00____oo.O.().Interval = 1000;
			this.O0__o_0_o._.().Items.AddRange(new ToolStripItem[]
			{
				this.oOOo00O.O0o.(),
				this.O_.o_.()
			});
			this.O0__o_0_o._.().Name = "MenuSend";
			this.O0__o_0_o._.().Size = new Size(125, 48);
			this.oOOo00O.O0o.().Name = "常规发送ToolStripMenuItem";
			this.oOOo00O.O0o.().Size = new Size(124, 22);
			this.oOOo00O.O0o.().Text = "常规发送";
			this.O_.o_.().Name = "弹窗发送ToolStripMenuItem";
			this.O_.o_.().Size = new Size(124, 22);
			this.O_.o_.().Text = "弹窗发送";
			this.o__oOoo.0.().Items.AddRange(new ToolStripItem[]
			{
				this.O.0OooO0__oOo.(),
				this.O_o_oOO0.0.(),
				this.o__oOoo.0.()
			});
			this.o__oOoo.0.().Name = "mnuCapture";
			this.o__oOoo.0.().Size = new Size(197, 70);
			this.O.0OooO0__oOo.().Name = "mnuItemCapture";
			this.O.0OooO0__oOo.().ShortcutKeys = (Keys)393295;
			this.O.0OooO0__oOo.().ShowShortcutKeys = false;
			this.O.0OooO0__oOo.().Size = new Size(196, 22);
			this.O.0OooO0__oOo.().Text = "屏幕截图 Ctrl+Alt+O";
			this.O_o_oOO0.0.().Name = "mnuHideWindow";
			this.O_o_oOO0.0.().Size = new Size(196, 22);
			this.O_o_oOO0.0.().Text = "截图时隐藏会话窗口";
			this.o__oOoo.0.().Name = "mnuHideMainWindow";
			this.o__oOoo.0.().Size = new Size(196, 22);
			this.o__oOoo.0.().Text = "截图时隐藏主界面窗口";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(825, 555);
			base.Controls.Add(this.ooOOO_O__O._.());
			base.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
			base.Name = "o0OO...o";
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "OpenQQ 2019";
			this.ooOOO_O__O._.().Panel1.ResumeLayout(false);
			this.ooOOO_O__O._.().Panel2.ResumeLayout(false);
			this.ooOOO_O__O._.().ResumeLayout(false);
			((ISupportInitialize)this.oO0o0o.O_0o.()).EndInit();
			this.oO0o0o.O_0o.().ResumeLayout(false);
			this.Oo_.oOoo00_.().ResumeLayout(false);
			((ISupportInitialize)this.oO0o0o.O_0o.()).EndInit();
			this.OOo__0O.__.().ResumeLayout(false);
			((ISupportInitialize)this.Oo_.oOoo00_.()).EndInit();
			((ISupportInitialize)this.Oo_.oOoo00_.()).EndInit();
			this.Oo_.oOoo00_.().ResumeLayout(false);
			this.OO0_o__._0.().ResumeLayout(false);
			this.o._o0O_oO.().Panel1.ResumeLayout(false);
			this.o._o0O_oO.().Panel2.ResumeLayout(false);
			this.o._o0O_oO.().Panel2.PerformLayout();
			this.o._o0O_oO.().ResumeLayout(false);
			((ISupportInitialize)this.Oo_.oOoo00_.()).EndInit();
			((ISupportInitialize)this.ooo__0O00o0_.o.()).EndInit();
			((ISupportInitialize)this.o_.OO_o__0O.()).EndInit();
			this.o._o0O_oO.().ResumeLayout(false);
			this.o._o0O_oO.().PerformLayout();
			this.O0._0O0__O.().ResumeLayout(false);
			this.O0._0O0__O.().PerformLayout();
			this.ooOOO_O__O._.().ResumeLayout(false);
			this.ooOOO_O__O._.().PerformLayout();
			((ISupportInitialize)this.OoO0OO0.o0Oo_O.()).EndInit();
			((ISupportInitialize)this.oo__.0O_oO.()).EndInit();
			((ISupportInitialize)this.OOOoo.0oo__o0_.()).EndInit();
			((ISupportInitialize)this.OOo_0oo__0.O_O.()).EndInit();
			((ISupportInitialize)this.oo._OOOOO_oo__.()).EndInit();
			((ISupportInitialize)this.OOO0OO0.O.()).EndInit();
			((ISupportInitialize)this.Oo.0OOO.()).EndInit();
			((ISupportInitialize)this.oo0O.oOoO00__O.()).EndInit();
			this.oO0o0o.O_0o.().ResumeLayout(false);
			this.oO0o0o.O_0o.().PerformLayout();
			((ISupportInitialize)this.oO0o0o.O_0o.()).EndInit();
			this.oo.0O0O0_0.().ResumeLayout(false);
			this.Oooo.__00_O0O_.().ResumeLayout(false);
			this.O.0O_00O.().ResumeLayout(false);
			this.O0__o_0_o._.().ResumeLayout(false);
			this.o__oOoo.0.().ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x00088F41 File Offset: 0x00087141
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.o0_.O_oO0_0OO_.;
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x00088F49 File Offset: 0x00087149
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.o0_.O_oO0_0OO_. = A_0;
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x00088F52 File Offset: 0x00087152
		[CompilerGenerated]
		internal virtual o0oOooOO00o0 <<EMPTY_NAME>>()
		{
			return this.O0oOO0.Oo_.;
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x00088F5C File Offset: 0x0008715C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(o0oOooOO00o0 A_0)
		{
			RangeEventHandler value = new RangeEventHandler(this.O_.o_.);
			RangeEventHandler value2 = new RangeEventHandler(this.OOO00____oo.O.);
			BeforeMouseDownEventHandler value3 = new BeforeMouseDownEventHandler(this.OoO.0OO.);
			EventHandler value4 = new EventHandler(this.O0.0O_o00OO.);
			EventHandler value5 = new EventHandler(this.o__0O.oOOO0O.);
			EventHandler value6 = new EventHandler(this.OoO0ooO.0__.);
			o0oOooOO00o0 o0oOO0.Oo_. = this.O0oOO0.Oo_.;
			if (o0oOO0.Oo_. != null)
			{
				o0oOO0.Oo_..AfterScroll -= value;
				o0oOO0.Oo_..AfterSelChange -= value2;
				o0oOO0.Oo_..BeforeMouseDown -= value3;
				o0oOO0.Oo_..DoubleClick -= value4;
				o0oOO0.Oo_..GotFocus -= value5;
				o0oOO0.Oo_..LostFocus -= value6;
			}
			this.O0oOO0.Oo_. = A_0;
			o0oOO0.Oo_. = this.O0oOO0.Oo_.;
			if (o0oOO0.Oo_. != null)
			{
				o0oOO0.Oo_..AfterScroll += value;
				o0oOO0.Oo_..AfterSelChange += value2;
				o0oOO0.Oo_..BeforeMouseDown += value3;
				o0oOO0.Oo_..DoubleClick += value4;
				o0oOO0.Oo_..GotFocus += value5;
				o0oOO0.Oo_..LostFocus += value6;
			}
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x0008903C File Offset: 0x0008723C
		[CompilerGenerated]
		internal virtual ImageList <<EMPTY_NAME>>()
		{
			return this.O0oOO0.Oo_.;
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x00089044 File Offset: 0x00087244
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ImageList A_0)
		{
			this.O0oOO0.Oo_. = A_0;
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x0008904D File Offset: 0x0008724D
		[CompilerGenerated]
		internal virtual O_O_o_o_O_o <<EMPTY_NAME>>()
		{
			return this.OO___0o0._.;
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x00089058 File Offset: 0x00087258
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_O_o_o_O_o A_0)
		{
			EventHandler value = new EventHandler(this.OO.0O0.);
			O_O_o_o_O_o oo___0o0._. = this.OO___0o0._.;
			if (oo___0o0._. != null)
			{
				oo___0o0._..SelectedIndexChanged -= value;
			}
			this.OO___0o0._. = A_0;
			oo___0o0._. = this.OO___0o0._.;
			if (oo___0o0._. != null)
			{
				oo___0o0._..SelectedIndexChanged += value;
			}
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x0008909B File Offset: 0x0008729B
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O0oOO0.Oo_.;
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x000890A3 File Offset: 0x000872A3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O0oOO0.Oo_. = A_0;
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x000890AC File Offset: 0x000872AC
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O.0o00.;
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x000890B4 File Offset: 0x000872B4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O.0o00. = A_0;
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x000890BD File Offset: 0x000872BD
		[CompilerGenerated]
		internal virtual o0oOooOO00o0 <<EMPTY_NAME>>()
		{
			return this.O.0o00.;
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x000890C8 File Offset: 0x000872C8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(o0oOooOO00o0 A_0)
		{
			RangeEventHandler value = new RangeEventHandler(this.O_.o_.);
			RangeEventHandler value2 = new RangeEventHandler(this.OOO00____oo.O.);
			BeforeMouseDownEventHandler value3 = new BeforeMouseDownEventHandler(this.OoO.0OO.);
			EventHandler value4 = new EventHandler(this.O0.0O_o00OO.);
			EventHandler value5 = new EventHandler(this.o__0O.oOOO0O.);
			EventHandler value6 = new EventHandler(this.Oo_0O0O.0.);
			EventHandler value7 = new EventHandler(this.Oo_0O0O.0.);
			EventHandler value8 = new EventHandler(this.OoO0ooO.0__.);
			o0oOooOO00o0 o.0o00. = this.O.0o00.;
			if (o.0o00. != null)
			{
				o.0o00..AfterScroll -= value;
				o.0o00..AfterSelChange -= value2;
				o.0o00..BeforeMouseDown -= value3;
				o.0o00..DoubleClick -= value4;
				o.0o00..GotFocus -= value5;
				o.0o00..SizeChanged -= value6;
				o.0o00..SizeChanged -= value7;
				o.0o00..LostFocus -= value8;
			}
			this.O.0o00. = A_0;
			o.0o00. = this.O.0o00.;
			if (o.0o00. != null)
			{
				o.0o00..AfterScroll += value;
				o.0o00..AfterSelChange += value2;
				o.0o00..BeforeMouseDown += value3;
				o.0o00..DoubleClick += value4;
				o.0o00..GotFocus += value5;
				o.0o00..SizeChanged += value6;
				o.0o00..SizeChanged += value7;
				o.0o00..LostFocus += value8;
			}
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x000891E8 File Offset: 0x000873E8
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0O_oO_OO0O.o.;
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x000891F0 File Offset: 0x000873F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			KeyEventHandler value = new KeyEventHandler(this.o_.oO00O.);
			C1TextBox c1TextBox = this.o0O_oO_OO0O.o.;
			if (c1TextBox != null)
			{
				c1TextBox.KeyDown -= value;
			}
			this.o0O_oO_OO0O.o. = A_0;
			c1TextBox = this.o0O_oO_OO0O.o.;
			if (c1TextBox != null)
			{
				c1TextBox.KeyDown += value;
			}
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x00089233 File Offset: 0x00087433
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO___0o0._.;
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x0008923C File Offset: 0x0008743C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo_0.0__.);
			C1Button oo___0o0._. = this.OO___0o0._.;
			if (oo___0o0._. != null)
			{
				oo___0o0._..Click -= value;
			}
			this.OO___0o0._. = A_0;
			oo___0o0._. = this.OO___0o0._.;
			if (oo___0o0._. != null)
			{
				oo___0o0._..Click += value;
			}
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x0008927F File Offset: 0x0008747F
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O_.o0O_o_0_.;
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x00089288 File Offset: 0x00087488
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			KeyEventHandler value = new KeyEventHandler(this.Oo0.oOOoo.);
			C1TextBox o_.o0O_o_0_. = this.O_.o0O_o_0_.;
			if (o_.o0O_o_0_. != null)
			{
				o_.o0O_o_0_..KeyDown -= value;
			}
			this.O_.o0O_o_0_. = A_0;
			o_.o0O_o_0_. = this.O_.o0O_o_0_.;
			if (o_.o0O_o_0_. != null)
			{
				o_.o0O_o_0_..KeyDown += value;
			}
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x000892CB File Offset: 0x000874CB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.Ooo_OoO.;
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x000892D4 File Offset: 0x000874D4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO__o0.o__0.);
			C1Button oo.Ooo_OoO. = this.OO.Ooo_OoO.;
			if (oo.Ooo_OoO. != null)
			{
				oo.Ooo_OoO..Click -= value;
			}
			this.OO.Ooo_OoO. = A_0;
			oo.Ooo_OoO. = this.OO.Ooo_OoO.;
			if (oo.Ooo_OoO. != null)
			{
				oo.Ooo_OoO..Click += value;
			}
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x00089317 File Offset: 0x00087517
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_.oO0OO_0OO0.;
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x00089320 File Offset: 0x00087520
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0_0oO.00_O_.);
			C1Button c1Button = this.o_.oO0OO_0OO0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_.oO0OO_0OO0. = A_0;
			c1Button = this.o_.oO0OO_0OO0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x00089363 File Offset: 0x00087563
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOO00.oooo.;
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x0008936C File Offset: 0x0008756C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_0o.O.);
			C1Button ooo00.oooo. = this.OOO00.oooo.;
			if (ooo00.oooo. != null)
			{
				ooo00.oooo..Click -= value;
			}
			this.OOO00.oooo. = A_0;
			ooo00.oooo. = this.OOO00.oooo.;
			if (ooo00.oooo. != null)
			{
				ooo00.oooo..Click += value;
			}
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x000893AF File Offset: 0x000875AF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo__0O0o_o_.0.;
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x000893B8 File Offset: 0x000875B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO_O0._0OO_O.);
			C1Button c1Button = this.oo__0O0o_o_.0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo__0O0o_o_.0. = A_0;
			c1Button = this.oo__0O0o_o_.0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x000893FB File Offset: 0x000875FB
		[CompilerGenerated]
		internal virtual O_O_o_o_O_o <<EMPTY_NAME>>()
		{
			return this.oO.o_o0__O.;
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x00089403 File Offset: 0x00087603
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_O_o_o_O_o A_0)
		{
			this.oO.o_o0__O. = A_0;
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x0008940C File Offset: 0x0008760C
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o_.oO0OO_0OO0.;
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x00089414 File Offset: 0x00087614
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o_.oO0OO_0OO0. = A_0;
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x0008941D File Offset: 0x0008761D
		[CompilerGenerated]
		internal virtual Ooo0 <<EMPTY_NAME>>()
		{
			return this.O0oOO0.Oo_.;
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x00089428 File Offset: 0x00087628
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Ooo0 A_0)
		{
			C1TopicBarClickEventHandler value = new C1TopicBarClickEventHandler(this.OO_.O_o_.);
			Ooo0 o0oOO0.Oo_. = this.O0oOO0.Oo_.;
			if (o0oOO0.Oo_. != null)
			{
				o0oOO0.Oo_..LinkClick -= value;
			}
			this.O0oOO0.Oo_. = A_0;
			o0oOO0.Oo_. = this.O0oOO0.Oo_.;
			if (o0oOO0.Oo_. != null)
			{
				o0oOO0.Oo_..LinkClick += value;
			}
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x0008946B File Offset: 0x0008766B
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.O_.o0O_o_0_.;
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x00089473 File Offset: 0x00087673
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.O_.o0O_o_0_. = A_0;
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x0008947C File Offset: 0x0008767C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.O0_OOo0_oO.;
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x00089484 File Offset: 0x00087684
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0_O_.0.);
			C1Button o.O0_OOo0_oO. = this.O.O0_OOo0_oO.;
			if (o.O0_OOo0_oO. != null)
			{
				o.O0_OOo0_oO..Click -= value;
			}
			this.O.O0_OOo0_oO. = A_0;
			o.O0_OOo0_oO. = this.O.O0_OOo0_oO.;
			if (o.O0_OOo0_oO. != null)
			{
				o.O0_OOo0_oO..Click += value;
			}
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x000894C7 File Offset: 0x000876C7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_oO.00OOo.;
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x000894D0 File Offset: 0x000876D0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo.Oo0_ooo.);
			C1Button oo_oO.00OOo. = this.Oo_oO.00OOo.;
			if (oo_oO.00OOo. != null)
			{
				oo_oO.00OOo..Click -= value;
			}
			this.Oo_oO.00OOo. = A_0;
			oo_oO.00OOo. = this.Oo_oO.00OOo.;
			if (oo_oO.00OOo. != null)
			{
				oo_oO.00OOo..Click += value;
			}
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x00089513 File Offset: 0x00087713
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0O000.O0.;
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x0008951C File Offset: 0x0008771C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo00O.o_.);
			C1Button o0O000.O0. = this.O0O000.O0.;
			if (o0O000.O0. != null)
			{
				o0O000.O0..Click -= value;
			}
			this.O0O000.O0. = A_0;
			o0O000.O0. = this.O0O000.O0.;
			if (o0O000.O0. != null)
			{
				o0O000.O0..Click += value;
			}
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x0008955F File Offset: 0x0008775F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_0O00o._o__.;
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x00089568 File Offset: 0x00087768
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.Oo0oO.);
			C1Button oo_0O00o._o__. = this.Oo_0O00o._o__.;
			if (oo_0O00o._o__. != null)
			{
				oo_0O00o._o__..Click -= value;
			}
			this.Oo_0O00o._o__. = A_0;
			oo_0O00o._o__. = this.Oo_0O00o._o__.;
			if (oo_0O00o._o__. != null)
			{
				oo_0O00o._o__..Click += value;
			}
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x000895AB File Offset: 0x000877AB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0_0.0O_0.;
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x000895B4 File Offset: 0x000877B4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOO_o0oo_.oOoO.);
			C1Button c1Button = this.o_0_0.0O_0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_0_0.0O_0. = A_0;
			c1Button = this.o_0_0.0O_0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x000895F7 File Offset: 0x000877F7
		[CompilerGenerated]
		internal virtual ToolTip <<EMPTY_NAME>>()
		{
			return this.o0_.O_oO0_0OO_.;
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x000895FF File Offset: 0x000877FF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolTip A_0)
		{
			this.o0_.O_oO0_0OO_. = A_0;
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x00089608 File Offset: 0x00087808
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.O__o0o.00_00oo.;
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x00089610 File Offset: 0x00087810
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.O__o0o.00_00oo. = A_0;
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x0008961C File Offset: 0x0008781C
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.o00o_oO_.OOOoo.;
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x00089630 File Offset: 0x00087830
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oO.0o00Oo.);
				ToolStripMenuItem toolStripMenuItem = this.o00o_oO_.OOOoo.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						toolStripMenuItem.Click += value;
						num = 2;
						continue;
					case 1:
						if (true)
						{
						}
						if (toolStripMenuItem != null)
						{
							num = 4;
							continue;
						}
						goto IL_62;
					case 2:
						return;
					case 3:
						if (toolStripMenuItem != null)
						{
							num = 0;
							continue;
						}
						return;
					case 4:
						toolStripMenuItem.Click -= value;
						num = 5;
						continue;
					case 5:
						goto IL_62;
					}
					break;
					IL_62:
					this.o00o_oO_.OOOoo. = A_0;
					toolStripMenuItem = this.o00o_oO_.OOOoo.;
					num = 3;
				}
			}
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x000896DC File Offset: 0x000878DC
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.o_o000O.000.;
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x000896F0 File Offset: 0x000878F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.OO0.Ooooo_O0.);
				ToolStripMenuItem toolStripMenuItem = this.o_o000O.000.;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_62;
					case 1:
						if (toolStripMenuItem != null)
						{
							num = 5;
							continue;
						}
						return;
					case 2:
						return;
					case 3:
						toolStripMenuItem.Click -= value;
						num = 0;
						continue;
					case 4:
						if (toolStripMenuItem != null)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						goto IL_62;
					case 5:
						toolStripMenuItem.Click += value;
						num = 2;
						continue;
					}
					break;
					IL_62:
					this.o_o000O.000. = A_0;
					toolStripMenuItem = this.o_o000O.000.;
					num = 1;
				}
			}
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x00089799 File Offset: 0x00087999
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.o_o000O.000.;
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x000897A1 File Offset: 0x000879A1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.o_o000O.000. = A_0;
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x000897AC File Offset: 0x000879AC
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.oOO_O0_.o.;
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x000897C0 File Offset: 0x000879C0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O0.0OO_.);
				ToolStripMenuItem toolStripMenuItem = this.oOO_O0_.o.;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (toolStripMenuItem != null)
						{
							num = 5;
							continue;
						}
						return;
					case 1:
						goto IL_5A;
					case 2:
						if (toolStripMenuItem != null)
						{
							num = 3;
							continue;
						}
						goto IL_5A;
					case 3:
						if (true)
						{
						}
						toolStripMenuItem.Click -= value;
						num = 1;
						continue;
					case 4:
						return;
					case 5:
						toolStripMenuItem.Click += value;
						num = 4;
						continue;
					}
					break;
					IL_5A:
					this.oOO_O0_.o. = A_0;
					toolStripMenuItem = this.oOO_O0_.o.;
					num = 0;
				}
			}
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x00089868 File Offset: 0x00087A68
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.o_o00o.0OOO.;
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x0008987C File Offset: 0x00087A7C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o_O_0_o0o0O.o0.);
				ToolStripMenuItem toolStripMenuItem = this.o_o00o.0OOO.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_5A;
					case 1:
						if (toolStripMenuItem != null)
						{
							num = 4;
							continue;
						}
						goto IL_5A;
					case 2:
						if (toolStripMenuItem != null)
						{
							num = 5;
							continue;
						}
						return;
					case 3:
						return;
					case 4:
						if (true)
						{
						}
						toolStripMenuItem.Click -= value;
						num = 0;
						continue;
					case 5:
						toolStripMenuItem.Click += value;
						num = 3;
						continue;
					}
					break;
					IL_5A:
					this.o_o00o.0OOO. = A_0;
					toolStripMenuItem = this.o_o00o.0OOO.;
					num = 2;
				}
			}
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x00089922 File Offset: 0x00087B22
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.Oo__O.;
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x0008992C File Offset: 0x00087B2C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O000oo._00O0.);
			C1Button oo.Oo__O. = this.OO.Oo__O.;
			if (oo.Oo__O. != null)
			{
				oo.Oo__O..Click -= value;
			}
			this.OO.Oo__O. = A_0;
			oo.Oo__O. = this.OO.Oo__O.;
			if (oo.Oo__O. != null)
			{
				oo.Oo__O..Click += value;
			}
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x0008996F File Offset: 0x00087B6F
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.OO__O00_0.O.;
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x00089977 File Offset: 0x00087B77
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.OO__O00_0.O. = A_0;
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x00089980 File Offset: 0x00087B80
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.ooO.O_.;
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x00089994 File Offset: 0x00087B94
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o.00__0oo_Oo.);
				ToolStripMenuItem toolStripMenuItem = this.ooO.O_.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						toolStripMenuItem.Click -= value;
						num = 2;
						continue;
					case 1:
						if (toolStripMenuItem != null)
						{
							num = 0;
							continue;
						}
						goto IL_5A;
					case 2:
						goto IL_5A;
					case 3:
						return;
					case 4:
						if (true)
						{
						}
						if (toolStripMenuItem != null)
						{
							num = 5;
							continue;
						}
						return;
					case 5:
						toolStripMenuItem.Click += value;
						num = 3;
						continue;
					}
					break;
					IL_5A:
					this.ooO.O_. = A_0;
					toolStripMenuItem = this.ooO.O_.;
					num = 4;
				}
			}
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x00089A40 File Offset: 0x00087C40
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O0_0OO_00._.;
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x00089A54 File Offset: 0x00087C54
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o0_ooOoo0O.OOO.);
				ToolStripMenuItem o0_0OO_00._. = this.O0_0OO_00._.;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (o0_0OO_00._. != null)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						goto IL_62;
					case 1:
						o0_0OO_00._..Click += value;
						num = 5;
						continue;
					case 2:
						o0_0OO_00._..Click -= value;
						num = 4;
						continue;
					case 3:
						if (o0_0OO_00._. != null)
						{
							num = 1;
							continue;
						}
						return;
					case 4:
						goto IL_62;
					case 5:
						return;
					}
					break;
					IL_62:
					this.O0_0OO_00._. = A_0;
					o0_0OO_00._. = this.O0_0OO_00._.;
					num = 3;
				}
			}
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x00089AFD File Offset: 0x00087CFD
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.OOO00.oooo.;
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x00089B05 File Offset: 0x00087D05
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.OOO00.oooo. = A_0;
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x00089B0E File Offset: 0x00087D0E
		[CompilerGenerated]
		internal virtual Ooo0 <<EMPTY_NAME>>()
		{
			return this.O.0o00.;
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x00089B18 File Offset: 0x00087D18
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Ooo0 A_0)
		{
			C1TopicBarClickEventHandler value = new C1TopicBarClickEventHandler(this.oOoO.0.);
			Ooo0 o.0o00. = this.O.0o00.;
			if (o.0o00. != null)
			{
				o.0o00..LinkClick -= value;
			}
			this.O.0o00. = A_0;
			o.0o00. = this.O.0o00.;
			if (o.0o00. != null)
			{
				o.0o00..LinkClick += value;
			}
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x00089B5B File Offset: 0x00087D5B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0._OOOOo0.;
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x00089B64 File Offset: 0x00087D64
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoO_.o0_0.);
			C1Button o0._OOOOo0. = this.O0._OOOOo0.;
			if (o0._OOOOo0. != null)
			{
				o0._OOOOo0..Click -= value;
			}
			this.O0._OOOOo0. = A_0;
			o0._OOOOo0. = this.O0._OOOOo0.;
			if (o0._OOOOo0. != null)
			{
				o0._OOOOo0..Click += value;
			}
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x00089BA7 File Offset: 0x00087DA7
		[CompilerGenerated]
		internal virtual System.Windows.Forms.Timer <<EMPTY_NAME>>()
		{
			return this.o0_.O_oO0_0OO_.;
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x00089BB0 File Offset: 0x00087DB0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.Timer A_0)
		{
			EventHandler value = new EventHandler(this.O0Oo0_0O0__._.);
			System.Windows.Forms.Timer timer = this.o0_.O_oO0_0OO_.;
			if (timer != null)
			{
				timer.Tick -= value;
			}
			this.o0_.O_oO0_0OO_. = A_0;
			timer = this.o0_.O_oO0_0OO_.;
			if (timer != null)
			{
				timer.Tick += value;
			}
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x00089BF3 File Offset: 0x00087DF3
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O__o0o.00_00oo.;
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x00089BFC File Offset: 0x00087DFC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			EventHandler value = new EventHandler(this.o_ooo__O0O0.0o.);
			EventHandler value2 = new EventHandler(this.oO.oOOOo.);
			MouseEventHandler value3 = new MouseEventHandler(this.o0_.0o.);
			Label o__o0o.00_00oo. = this.O__o0o.00_00oo.;
			if (o__o0o.00_00oo. != null)
			{
				o__o0o.00_00oo..MouseEnter -= value;
				o__o0o.00_00oo..MouseLeave -= value2;
				o__o0o.00_00oo..MouseDown -= value3;
			}
			this.O__o0o.00_00oo. = A_0;
			o__o0o.00_00oo. = this.O__o0o.00_00oo.;
			if (o__o0o.00_00oo. != null)
			{
				o__o0o.00_00oo..MouseEnter += value;
				o__o0o.00_00oo..MouseLeave += value2;
				o__o0o.00_00oo..MouseDown += value3;
			}
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x00089C75 File Offset: 0x00087E75
		[CompilerGenerated]
		internal virtual Panel <<EMPTY_NAME>>()
		{
			return this.o00o_oO_.OOOoo.;
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x00089C7D File Offset: 0x00087E7D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Panel A_0)
		{
			this.o00o_oO_.OOOoo. = A_0;
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x00089C86 File Offset: 0x00087E86
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.0o00.;
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x00089C90 File Offset: 0x00087E90
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			EventHandler value = new EventHandler(this.o0o00o00_o__.O.);
			Label o.0o00. = this.O.0o00.;
			if (o.0o00. != null)
			{
				o.0o00..Click -= value;
			}
			this.O.0o00. = A_0;
			o.0o00. = this.O.0o00.;
			if (o.0o00. != null)
			{
				o.0o00..Click += value;
			}
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x00089CD3 File Offset: 0x00087ED3
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O._o_O_ooooO.;
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x00089CDC File Offset: 0x00087EDC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			EventHandler value = new EventHandler(this.ooOOOO__00O.O.);
			Label o._o_O_ooooO. = this.O._o_O_ooooO.;
			if (o._o_O_ooooO. != null)
			{
				o._o_O_ooooO..Click -= value;
			}
			this.O._o_O_ooooO. = A_0;
			o._o_O_ooooO. = this.O._o_O_ooooO.;
			if (o._o_O_ooooO. != null)
			{
				o._o_O_ooooO..Click += value;
			}
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x00089D1F File Offset: 0x00087F1F
		[CompilerGenerated]
		internal virtual Panel <<EMPTY_NAME>>()
		{
			return this.O_.o0O_o_0_.;
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x00089D27 File Offset: 0x00087F27
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Panel A_0)
		{
			this.O_.o0O_o_0_. = A_0;
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x00089D30 File Offset: 0x00087F30
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_o00o.0OOO.;
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x00089D38 File Offset: 0x00087F38
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			EventHandler value = new EventHandler(this.O_o0._O_.);
			Label label = this.o_o00o.0OOO.;
			if (label != null)
			{
				label.Click -= value;
			}
			this.o_o00o.0OOO. = A_0;
			label = this.o_o00o.0OOO.;
			if (label != null)
			{
				label.Click += value;
			}
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x00089D7B File Offset: 0x00087F7B
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0_.O_oO0_0OO_.;
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x00089D84 File Offset: 0x00087F84
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.o0o_O0o_0oOO.0.);
			RadioButton radioButton = this.o0_.O_oO0_0OO_.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.o0_.O_oO0_0OO_. = A_0;
			radioButton = this.o0_.O_oO0_0OO_.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x00089DC7 File Offset: 0x00087FC7
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O_.o0O_o_0_.;
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x00089DD0 File Offset: 0x00087FD0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.oO00.O_O.);
			RadioButton o_.o0O_o_0_. = this.O_.o0O_o_0_.;
			if (o_.o0O_o_0_. != null)
			{
				o_.o0O_o_0_..CheckedChanged -= value;
			}
			this.O_.o0O_o_0_. = A_0;
			o_.o0O_o_0_. = this.O_.o0O_o_0_.;
			if (o_.o0O_o_0_. != null)
			{
				o_.o0O_o_0_..CheckedChanged += value;
			}
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x00089E13 File Offset: 0x00088013
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0oO_0__0__._0.;
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x00089E1C File Offset: 0x0008801C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.o0O0_O0.0.);
			RadioButton radioButton = this.o0oO_0__0__._0.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.o0oO_0__0__._0. = A_0;
			radioButton = this.o0oO_0__0__._0.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x00089E5F File Offset: 0x0008805F
		[CompilerGenerated]
		internal virtual Panel <<EMPTY_NAME>>()
		{
			return this.o0oO_0__0__._0.;
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x00089E67 File Offset: 0x00088067
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Panel A_0)
		{
			this.o0oO_0__0__._0. = A_0;
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x00089E70 File Offset: 0x00088070
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0o.o_.;
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x00089E78 File Offset: 0x00088078
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			EventHandler value = new EventHandler(this.o0oo.o0OO0O.);
			Label label = this.o0o.o_.;
			if (label != null)
			{
				label.Click -= value;
			}
			this.o0o.o_. = A_0;
			label = this.o0o.o_.;
			if (label != null)
			{
				label.Click += value;
			}
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x00089EBB File Offset: 0x000880BB
		[CompilerGenerated]
		internal virtual ToolStripSeparator <<EMPTY_NAME>>()
		{
			return this.o00o_oO_.OOOoo.;
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x00089EC3 File Offset: 0x000880C3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripSeparator A_0)
		{
			this.o00o_oO_.OOOoo. = A_0;
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x00089ECC File Offset: 0x000880CC
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.oo.oOo0.;
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x00089EE0 File Offset: 0x000880E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O0Oo.oo_0_.);
				ToolStripMenuItem toolStripMenuItem = this.oo.oOo0.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_62;
					case 1:
						if (true)
						{
						}
						if (toolStripMenuItem != null)
						{
							num = 5;
							continue;
						}
						goto IL_62;
					case 2:
						if (toolStripMenuItem != null)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						return;
					case 4:
						toolStripMenuItem.Click += value;
						num = 3;
						continue;
					case 5:
						toolStripMenuItem.Click -= value;
						num = 0;
						continue;
					}
					break;
					IL_62:
					this.oo.oOo0. = A_0;
					toolStripMenuItem = this.oo.oOo0.;
					num = 2;
				}
			}
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x00089F89 File Offset: 0x00088189
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOOo.0.;
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x00089F94 File Offset: 0x00088194
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			MouseEventHandler value = new MouseEventHandler(this.oOoO.0.);
			C1Button c1Button = this.oOOo.0.;
			if (c1Button != null)
			{
				c1Button.MouseDown -= value;
			}
			this.oOOo.0. = A_0;
			c1Button = this.oOOo.0.;
			if (c1Button != null)
			{
				c1Button.MouseDown += value;
			}
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x00089FD7 File Offset: 0x000881D7
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.oOOO.0Oo0o00.;
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x00089FDF File Offset: 0x000881DF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.oOOO.0Oo0o00. = A_0;
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x00089FE8 File Offset: 0x000881E8
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.ooOo0_.O.;
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x00089FFC File Offset: 0x000881FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O0O000.O0.);
				ToolStripMenuItem toolStripMenuItem = this.ooOo0_.O.;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						toolStripMenuItem.Click += value;
						num = 5;
						continue;
					case 1:
						if (toolStripMenuItem != null)
						{
							num = 0;
							continue;
						}
						return;
					case 2:
						if (toolStripMenuItem != null)
						{
							num = 4;
							continue;
						}
						goto IL_5A;
					case 3:
						goto IL_5A;
					case 4:
						toolStripMenuItem.Click -= value;
						num = 3;
						continue;
					case 5:
						return;
					}
					break;
					IL_5A:
					this.ooOo0_.O. = A_0;
					toolStripMenuItem = this.ooOo0_.O.;
					if (true)
					{
					}
					num = 1;
				}
			}
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x0008A0A8 File Offset: 0x000882A8
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.Oo_._o.;
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x0008A0BC File Offset: 0x000882BC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.Oo_oO.00OOo.);
				ToolStripMenuItem oo_._o. = this.Oo_._o.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (oo_._o. != null)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						if (true)
						{
						}
						if (oo_._o. != null)
						{
							num = 5;
							continue;
						}
						goto IL_62;
					case 2:
						goto IL_62;
					case 3:
						oo_._o..Click += value;
						num = 4;
						continue;
					case 4:
						return;
					case 5:
						oo_._o..Click -= value;
						num = 2;
						continue;
					}
					break;
					IL_62:
					this.Oo_._o. = A_0;
					oo_._o. = this.Oo_._o.;
					num = 0;
				}
			}
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x0008A165 File Offset: 0x00088365
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.ooO.O_.;
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x0008A16D File Offset: 0x0008836D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.ooO.O_. = A_0;
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x0008A178 File Offset: 0x00088378
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.o000.oO.;
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x0008A18C File Offset: 0x0008838C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O0_0._o0Oo.);
				ToolStripMenuItem toolStripMenuItem = this.o000.oO.;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (toolStripMenuItem != null)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						return;
					case 2:
						goto IL_5A;
					case 3:
						toolStripMenuItem.Click += value;
						num = 1;
						continue;
					case 4:
						if (toolStripMenuItem != null)
						{
							num = 5;
							continue;
						}
						goto IL_5A;
					case 5:
						if (true)
						{
						}
						toolStripMenuItem.Click -= value;
						num = 2;
						continue;
					}
					break;
					IL_5A:
					this.o000.oO. = A_0;
					toolStripMenuItem = this.o000.oO.;
					num = 0;
				}
			}
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x0008A234 File Offset: 0x00088434
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.oOoOo.0.;
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x0008A248 File Offset: 0x00088448
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O___0O0.O_.);
				ToolStripMenuItem toolStripMenuItem = this.oOoOo.0.;
				int num = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						toolStripMenuItem.Click += value;
						num = 5;
						continue;
					case 1:
						if (toolStripMenuItem != null)
						{
							num = 4;
							continue;
						}
						goto IL_62;
					case 2:
						goto IL_62;
					case 3:
						if (toolStripMenuItem != null)
						{
							num = 0;
							continue;
						}
						return;
					case 4:
						toolStripMenuItem.Click -= value;
						num = 2;
						continue;
					case 5:
						return;
					}
					break;
					IL_62:
					this.oOoOo.0. = A_0;
					toolStripMenuItem = this.oOoOo.0.;
					num = 3;
				}
			}
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x0008A2F1 File Offset: 0x000884F1
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__o.ooO00__.;
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x0008A2FC File Offset: 0x000884FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo_Oo_o_O0.o.);
			C1Button o__o.ooO00__. = this.O__o.ooO00__.;
			if (o__o.ooO00__. != null)
			{
				o__o.ooO00__..Click -= value;
			}
			this.O__o.ooO00__. = A_0;
			o__o.ooO00__. = this.O__o.ooO00__.;
			if (o__o.ooO00__. != null)
			{
				o__o.ooO00__..Click += value;
			}
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x0008A340 File Offset: 0x00088540
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.o_.__oo00_0.;
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x0008A354 File Offset: 0x00088554
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oo._0_OOO_o_O.);
				ToolStripMenuItem toolStripMenuItem = this.o_.__oo00_0.;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_62;
					case 1:
						toolStripMenuItem.Click += value;
						num = 3;
						continue;
					case 2:
						if (toolStripMenuItem != null)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						return;
					case 4:
						if (toolStripMenuItem != null)
						{
							if (true)
							{
							}
							num = 5;
							continue;
						}
						goto IL_62;
					case 5:
						toolStripMenuItem.Click -= value;
						num = 0;
						continue;
					}
					break;
					IL_62:
					this.o_.__oo00_0. = A_0;
					toolStripMenuItem = this.o_.__oo00_0.;
					num = 2;
				}
			}
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x0008A400 File Offset: 0x00088600
		public f4(IMClient A_0)
		{
			base.Activated += this.O0.oO0O.;
			base.FormClosed += this.OoO.0OO.;
			base.FormClosing += this.OoO.0OO.;
			base.KeyDown += this.O_O.Oo0O.;
			base.Load += this.o_O.Oo0_oo.;
			this.O0oOO0.Oo_. = new DataTable();
			this.O___0O0.O_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			foreach (C1FlexGrid c1FlexGrid in new C1FlexGrid[]
			{
				this.Oo_.oOoo00_.(),
				this.oO0o0o.O_0o.()
			})
			{
				c1FlexGrid.Styles.Normal.Border.Style = C1.Win.C1FlexGrid.BorderStyleEnum.None;
				c1FlexGrid.Styles.EmptyArea.BackColor = this.Oo_.oOoo00_.().Styles.Normal.BackColor;
				c1FlexGrid.Styles.EmptyArea.Border.Style = C1.Win.C1FlexGrid.BorderStyleEnum.None;
			}
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.oO0o0o.O_0o.()
			});
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.Oo_.oOoo00_.()
			});
			this.o0O_oO_OO0O.o. = A_0;
			C1TopicPage c1TopicPage = new C1TopicPage();
			c1TopicPage.Text = "正在会话";
			c1TopicPage.ImageList = this.o0_O000O0.OO00.();
			this.oO0o0o.O_0o.().Pages.Add(c1TopicPage);
			try
			{
				foreach (OOO_0 ooo_ in A_0.oOo_o____o.o..Values)
				{
					C1TopicLink c1TopicLink = new C1TopicLink();
					c1TopicLink = new C1TopicLink();
					if (ooo_.O_o000o._. > 0)
					{
						c1TopicLink.Text = ooo_.oo__o0_O0.o00.() + "(" + Conversions.ToString(ooo_.O_o000o._.) + ")";
					}
					else
					{
						c1TopicLink.Text = ooo_.oo__o0_O0.o00.();
					}
					c1TopicLink.Tag = ooo_;
					c1TopicLink.ImageIndex = 9;
					c1TopicPage.Links.Add(c1TopicLink);
				}
			}
			finally
			{
				Dictionary<string, OOO_0>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			try
			{
				foreach (oOO_O oOO_O in A_0.oOo_o____o.o..Values)
				{
					C1TopicLink c1TopicLink2 = new C1TopicLink();
					c1TopicLink2 = new C1TopicLink();
					if (oOO_O.O_o000o._. > 0)
					{
						c1TopicLink2.Text = oOO_O.O._0oOOoooOoO.() + "(" + Conversions.ToString(oOO_O.O_o000o._.) + ")";
					}
					else
					{
						c1TopicLink2.Text = oOO_O.O._0oOOoooOoO.();
					}
					c1TopicLink2.Tag = oOO_O;
					c1TopicLink2.ImageIndex = 9;
					c1TopicPage.Links.Add(c1TopicLink2);
				}
			}
			finally
			{
				Dictionary<string, oOO_O>.ValueCollection.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			try
			{
				foreach (IMBuddy imbuddy in A_0.Buddies)
				{
					C1TopicPage c1TopicPage2 = this.oO0o0o.O_0o.().FindPage(imbuddy.UserGroup);
					if (c1TopicPage2 == null && Operators.CompareString(imbuddy.Name, "[System]", true) != 0)
					{
						c1TopicPage2 = new C1TopicPage();
						c1TopicPage2.Text = imbuddy.UserGroup;
						c1TopicPage2.Collapsed = true;
						c1TopicPage2.ImageList = this.o0_O000O0.OO00.();
						this.oO0o0o.O_0o.().Pages.Add(c1TopicPage2);
					}
					C1TopicLink c1TopicLink3 = new C1TopicLink();
					c1TopicLink3.Text = imbuddy.SimpleName;
					c1TopicLink3.Tag = imbuddy;
					if (Operators.CompareString(imbuddy.Name, "[System]", true) == 0)
					{
						if (imbuddy.O_o000o._. > 0)
						{
							c1TopicLink3.Text = imbuddy.SimpleName + "(" + Conversions.ToString(imbuddy.O_o000o._.) + ")";
						}
						else
						{
							c1TopicLink3.Text = imbuddy.SimpleName;
						}
						c1TopicLink3.ImageIndex = 18;
						c1TopicPage.Links.Add(c1TopicLink3);
					}
					else
					{
						if (imbuddy.FromWeChat)
						{
							c1TopicLink3.ImageIndex = 20;
						}
						else if (imbuddy.OnLine)
						{
							c1TopicLink3.ImageIndex = 11;
						}
						else
						{
							c1TopicLink3.ImageIndex = 12;
						}
						c1TopicPage2.Links.Add(c1TopicLink3);
						if (A_0.oo.O__..Select("Name = '" + imbuddy.Name + "'", "").Length > 0)
						{
							c1TopicLink3 = new C1TopicLink();
							if (imbuddy.O_o000o._. > 0)
							{
								c1TopicLink3.Text = imbuddy.SimpleName + "(" + Conversions.ToString(imbuddy.O_o000o._.) + ")";
							}
							else
							{
								c1TopicLink3.Text = imbuddy.SimpleName;
							}
							c1TopicLink3.Tag = imbuddy;
							if (imbuddy.FromWeChat)
							{
								c1TopicLink3.ImageIndex = 20;
							}
							else if (imbuddy.OnLine)
							{
								c1TopicLink3.ImageIndex = 0;
							}
							else
							{
								c1TopicLink3.ImageIndex = 1;
							}
							c1TopicPage.Links.Add(c1TopicLink3);
						}
					}
				}
			}
			finally
			{
				IEnumerator<IMBuddy> enumerator3;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
			}
			try
			{
				foreach (object obj in this.oO0o0o.O_0o.().Pages)
				{
					C1TopicPage c1TopicPage3 = (C1TopicPage)obj;
					List<C1TopicLink> list = new List<C1TopicLink>();
					try
					{
						foreach (object obj2 in c1TopicPage3.Links)
						{
							C1TopicLink c1TopicLink4 = (C1TopicLink)obj2;
							if (((IMBuddy)c1TopicLink4.Tag).OnLine || c1TopicLink4.Tag is OOO_0 || c1TopicLink4.Tag is oOO_O)
							{
								list.Add(c1TopicLink4);
							}
						}
					}
					finally
					{
						IEnumerator enumerator5;
						if (enumerator5 is IDisposable)
						{
							(enumerator5 as IDisposable).Dispose();
						}
					}
					if (list.Count > 0)
					{
						int num = list.Count - 1;
						for (int j = 0; j <= num; j++)
						{
							c1TopicPage3.Links.Remove(list[j]);
							c1TopicPage3.Links.Insert(j, list[j]);
						}
					}
					list.Clear();
				}
			}
			finally
			{
				IEnumerator enumerator4;
				if (enumerator4 is IDisposable)
				{
					(enumerator4 as IDisposable).Dispose();
				}
			}
			if (c1TopicPage.Links.Count == 0)
			{
				c1TopicPage.PageVisible = false;
			}
			this.oO.__o.().Image = OO_00oOO.GetImage("first.ico");
			this.O0__OO0OO._.().Image = OO_00oOO.GetImage("prev.ico");
			this.oo_.O0.().Image = OO_00oOO.GetImage("next.ico");
			this.o.OOoo__.().Image = OO_00oOO.GetImage("last.ico");
			this.Text = this.Text + "(" + A_0.UserName + ")";
			this.Oo_.oOoo00_.().Styles.Add("Sender", this.Oo_.oOoo00_.().Styles.Normal).ForeColor = Color.Green;
			this.Oo_.oOoo00_.().Styles.Add("Receiver", this.Oo_.oOoo00_.().Styles.Normal).ForeColor = Color.Blue;
			CellStyle cellStyle = this.Oo_.oOoo00_.().Styles.Add("Date", this.Oo_.oOoo00_.().Styles.Normal);
			cellStyle.TextAlign = TextAlignEnum.CenterCenter;
			cellStyle.ForeColor = Color.DarkOrange;
			CellStyle cellStyle2 = this.Oo_.oOoo00_.().Styles.Add("SendContent", this.Oo_.oOoo00_.().Styles.Normal);
			cellStyle2.TextAlign = TextAlignEnum.LeftCenter;
			cellStyle2.ImageAlign = ImageAlignEnum.LeftCenter;
			CellStyle cellStyle3 = this.Oo_.oOoo00_.().Styles.Add("ReceiveContent", this.Oo_.oOoo00_.().Styles.Normal);
			cellStyle3.TextAlign = TextAlignEnum.LeftCenter;
			cellStyle3.ImageAlign = ImageAlignEnum.LeftCenter;
			CellStyle cellStyle4 = this.Oo_.oOoo00_.().Styles.Add("MeetingTitle", this.Oo_.oOoo00_.().Styles.Normal);
			cellStyle4.TextAlign = TextAlignEnum.LeftCenter;
			cellStyle4.ForeColor = Color.Salmon;
			CellStyle cellStyle5 = this.Oo_.oOoo00_.().Styles.Add("Loading", this.Oo_.oOoo00_.().Styles.Normal);
			cellStyle5.ForeColor = Color.LightSalmon;
			cellStyle5.Font = new Font("Arial", 12f, FontStyle.Bold);
			this.Oo_.oOoo00_.().Styles.Add("System", this.Oo_.oOoo00_.().Styles.Normal).ForeColor = Color.DarkGray;
			this.oO0o0o.O_0o.().Styles.Add("Sender", this.Oo_.oOoo00_.().Styles.Normal).ForeColor = Color.Green;
			this.oO0o0o.O_0o.().Styles.Add("Receiver", this.Oo_.oOoo00_.().Styles.Normal).ForeColor = Color.Blue;
			CellStyle cellStyle6 = this.oO0o0o.O_0o.().Styles.Add("Date", this.Oo_.oOoo00_.().Styles.Normal);
			cellStyle6.TextAlign = TextAlignEnum.CenterCenter;
			cellStyle6.ForeColor = Color.DarkOrange;
			CellStyle cellStyle7 = this.oO0o0o.O_0o.().Styles.Add("SendContent", this.Oo_.oOoo00_.().Styles.Normal);
			cellStyle7.TextAlign = TextAlignEnum.LeftCenter;
			cellStyle7.ImageAlign = ImageAlignEnum.LeftCenter;
			CellStyle cellStyle8 = this.oO0o0o.O_0o.().Styles.Add("ReceiveContent", this.Oo_.oOoo00_.().Styles.Normal);
			cellStyle8.TextAlign = TextAlignEnum.LeftCenter;
			cellStyle8.ImageAlign = ImageAlignEnum.LeftCenter;
			CellStyle cellStyle9 = this.oO0o0o.O_0o.().Styles.Add("MeetingTitle", this.Oo_.oOoo00_.().Styles.Normal);
			cellStyle9.TextAlign = TextAlignEnum.LeftCenter;
			cellStyle9.ForeColor = Color.Salmon;
			CellStyle cellStyle10 = this.oO0o0o.O_0o.().Styles.Add("Loading", this.Oo_.oOoo00_.().Styles.Normal);
			cellStyle10.ForeColor = Color.LightSalmon;
			cellStyle10.Font = new Font("Arial", 12f, FontStyle.Bold);
			this.oO0o0o.O_0o.().Styles.Add("System", this.Oo_.oOoo00_.().Styles.Normal).ForeColor = Color.DarkGray;
			this.Oo_.oOoo00_.().Styles.Normal.WordWrap = true;
			this.oO0o0o.O_0o.().Styles.Normal.WordWrap = true;
			this.Oo_.oOoo00_.().Cols[0].Width = 8;
			this.oO0o0o.O_0o.().Cols[0].Width = 8;
			IMFontProperty imfontProperty = new IMFontProperty(this.Oo_.oOoo00_.().Styles["SendContent"], this.Oo_.oOoo00_.().Styles["ReceiveContent"]);
			IMFontProperty imfontProperty2 = new IMFontProperty(this.oO0o0o.O_0o.().Styles["SendContent"], this.oO0o0o.O_0o.().Styles["ReceiveContent"]);
			string file = OO_00oOO.ProjectPath + "QQClient\\" + this.o0O_oO_OO0O.o..UserName + ".cfg";
			if (OO_00oOO.FileSys.FileExists(file))
			{
				string a_ = OO_00oOO.FileSys.ReadAllText(file);
				O__OO0__O.oO_OO0.OOoOO.(imfontProperty, a_, '\v');
				O__OO0__O.oO_OO0.OOoOO.(imfontProperty2, a_, '\v');
				imfontProperty.O0o0__0__OO._.();
				imfontProperty2.O0o0__0__OO._.();
			}
			this.OOO00____oo.O.().Font = this.Oo_.oOoo00_.().Styles["SendContent"].Font;
			this.OOO00____oo.O.().ForeColor = this.Oo_.oOoo00_.().Styles["SendContent"].ForeColor;
			this.o0O_oO_OO0O.o. = new OleDbDataAdapter("Select * From Messages Where [_Identify] is null", A_0.OoO.000O0o.);
			this.o0O_oO_OO0O.o..FillSchema(this.O0oOO0.Oo_., SchemaType.Source);
			this.o0O_oO_OO0O.o. = new DataTable(this.O0oOO0.Oo_., this.o0O_oO_OO0O.o., A_0.OoO.000O0o., "Messages", null);
			foreach (DataRow dataRow in this.o0O_oO_OO0O.o..o.0_0O..Select("", "[DateTime] Desc"))
			{
				this.oOoO.0.(dataRow["MeetingName"].ToString(), dataRow["MeetingKey"].ToString(), dataRow["Hostess"].ToString(), dataRow["Description"].ToString(), dataRow["Members"].ToString(), Conversions.ToDate(dataRow["DateTime"]), -1);
			}
			this.ooOOO_O__O._.().Parent.Controls.Remove(this.ooOOO_O__O._.());
			base.KeyPreview = true;
			this.O.ooOo00o.();
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x0008B0EC File Offset: 0x000892EC
		internal void <<EMPTY_NAME>>(C1TopicLink A_0)
		{
			C1TopicBarClickEventArgs a_ = new C1TopicBarClickEventArgs(A_0.TopicPage, A_0);
			this.OO_.O_o_.(this.oO0o0o.O_0o.(), a_);
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x0008B114 File Offset: 0x00089314
		private void <<EMPTY_NAME>>(object A_0, C1TopicBarClickEventArgs A_1)
		{
			if (this.o0O_oO_OO0O.o. != A_1.Link)
			{
				if (this.o0O_oO_OO0O.o. != null)
				{
					if (this.o0O_oO_OO0O.o..Tag is IMBuddy)
					{
						this.o0O_oO_OO0O.o..Text = ((IMBuddy)this.o0O_oO_OO0O.o..Tag).SimpleName;
					}
					else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
					{
						this.o0O_oO_OO0O.o..Text = ((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).OOO.0___oO.();
					}
				}
				A_1.Link.Text = ((IMBuddy)A_1.Link.Tag).SimpleName + "←";
				bool flag;
				if (this.o0O_oO_OO0O.o. == null)
				{
					flag = true;
				}
				else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
				{
					if ((!(A_1.Link.Tag is OOO_0) || Operators.CompareString(((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).o0_O._o_0_0O0.(), ((OOO_0)A_1.Link.Tag).o0.o_O_Oo_00o_.(), true) != 0) && (!(A_1.Link.Tag is oOO_O) || Operators.CompareString(((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).o0_O._o_0_0O0.(), ((oOO_O)A_1.Link.Tag).o00o0_O_.____.(), true) != 0))
					{
						flag = true;
					}
				}
				else if (this.o0O_oO_OO0O.o..Tag != A_1.Link.Tag)
				{
					flag = true;
				}
				this.o0O_oO_OO0O.o. = A_1.Link;
				if (flag)
				{
					this.Oo_.oOoo00_.().Rows.Count = 0;
					this.oO0o0o.O_0o.().Rows.Count = 0;
					this.Oo_.oOoo00_.().O0oo_.O_0.(default(DateTime));
					this.oO0o0o.O_0o.().O0oo_.O_0.(default(DateTime));
					if (A_1.Link.Tag is OOO_0)
					{
						OOO_0 ooo_ = (OOO_0)A_1.Link.Tag;
						this.O__o0o.__.(this.Oo_.oOoo00_.(), ooo_.oo__o0_O0.o00.(), this.o0O_oO_OO0O.o..UserName, ooo_.o0_OO0__.oooO_.(), ooo_.O_O0o0._0.(), ooo_.oo.___.());
					}
					if (A_1.Link.Tag is oOO_O)
					{
						oOO_O oOO_O = (oOO_O)A_1.Link.Tag;
						this.O__o0o.__.(this.Oo_.oOoo00_.(), oOO_O.O._0oOOoooOoO.(), oOO_O.o0_o.00o__O.().Name, oOO_O.o0_o.00o__O.(), oOO_O.O___o.O0Ooo_0O.(), oOO_O.o0_o.00o__O.());
					}
					this.o0o0o.00.();
					if (this.Oo_.oOoo00_.().SelectedIndex == 0)
					{
						this.OOo_0o0._o0Oo. = true;
					}
					else
					{
						this.OOo_0o0._o0Oo. = false;
						this.O__o0o.__.(-1, false, false);
					}
				}
				this.OOO00____oo.O.().Value = "";
				if (!this.oo0O.oOoO00__O.().Enabled)
				{
					this.o_.OO_o__0O.().Enabled = true;
					this.OOO0OO0.O.().Enabled = true;
					this.OOo_0oo__0.O_O.().Enabled = true;
					this.oo._OOOOO_oo__.().Enabled = true;
					this.oo0O.oOoO00__O.().Enabled = true;
					this.OOO00____oo.O.().Enabled = true;
					this.OoO0OO0.o0Oo_O.().Enabled = true;
				}
			}
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x0008B431 File Offset: 0x00089631
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.Oo.0OOO.().Focus();
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x0008B43F File Offset: 0x0008963F
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			this.o0O_oO_OO0O.o..OOooO._o0_. = null;
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x0008B45D File Offset: 0x0008965D
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Return && A_1.Control)
			{
				this.oo0O.oOoO00__O.().PerformClick();
			}
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x0008B47C File Offset: 0x0008967C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0O_oO_OO0O.o. != null && Operators.CompareString(this.OOO00____oo.O.().Text, "", true) != 0)
			{
				if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
				{
					if (((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).oO0O0o__.O0__.())
					{
						return;
					}
					this.o_.oO00O.();
				}
				else
				{
					this.oooo_o._000o_.();
				}
				string text = o0000O___0.OO0_.0_.(this.OOO00____oo.O.().Text).Replace("\u0002", "");
				if (Operators.CompareString(text, "", true) != 0)
				{
					if (this.o0O_oO_OO0O.o..Tag is OOO_0)
					{
						this.o0O_oO_OO0O.o..O.oooO___OO.(((OOO_0)this.o0O_oO_OO0O.o..Tag).o0.o_O_Oo_00o_.(), text, true);
					}
					else if (this.o0O_oO_OO0O.o..Tag is oOO_O)
					{
						this.o0O_oO_OO0O.o..O.oooO___OO.(((oOO_O)this.o0O_oO_OO0O.o..Tag).o00o0_O_.____.(), text, true);
					}
					else
					{
						if (!(this.o0O_oO_OO0O.o..Tag is IMBuddy))
						{
							return;
						}
						IMBuddy imbuddy = (IMBuddy)this.o0O_oO_OO0O.o..Tag;
						if (Operators.CompareString(imbuddy.Name, "[System]", true) == 0)
						{
							return;
						}
						if (imbuddy.OnLine)
						{
							this.o0O_oO_OO0O.o..O000o._0_. = this.o0O_oO_OO0O.o..O000o._0_. + 1;
							this.o0O_oO_OO0O.o..O.Oo0OO00..Add(this.o0O_oO_OO0O.o..O000o._0_., new OOo(imbuddy, text));
							if (Control.ModifierKeys == Keys.Control)
							{
								this.o0O_oO_OO0O.o..Send(imbuddy.Name, string.Concat(new string[]
								{
									"={",
									text,
									"\u0004",
									this.o0O_oO_OO0O.o..O000o._0_..ToString(),
									"}="
								}), true, true);
							}
							else
							{
								this.o0O_oO_OO0O.o..Send(imbuddy.Name, string.Concat(new string[]
								{
									"={",
									text,
									"\u0004",
									this.o0O_oO_OO0O.o..O000o._0_..ToString(),
									"}="
								}), true, false);
							}
						}
						else
						{
							this.o0O_oO_OO0O.o..Send(imbuddy.Name, "={" + text + "}=", true, false);
						}
						if (text.StartsWith("{!}"))
						{
							text = text.Substring(3);
						}
						this.o0O_oO_OO0O.o..O.oooO___OO.(imbuddy.Name, text, 2, 1, null);
					}
					this.OOO00____oo.O.().Value = "";
				}
			}
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x0008B718 File Offset: 0x00089918
		internal void <<EMPTY_NAME>>(string A_0)
		{
			if (this.o0O_oO_OO0O.o. != null)
			{
				if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
				{
					if (((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).oO0O0o__.O0__.())
					{
						return;
					}
					this.o_.oO00O.();
				}
				else
				{
					this.oooo_o._000o_.();
				}
				if (Operators.CompareString(A_0, "", true) != 0)
				{
					string text = "\u0002=[" + A_0 + "]=";
					if (this.o0O_oO_OO0O.o..Tag is OOO_0)
					{
						this.o0O_oO_OO0O.o..O.oooO___OO.(((OOO_0)this.o0O_oO_OO0O.o..Tag).o0.o_O_Oo_00o_.(), text, true);
						return;
					}
					if (this.o0O_oO_OO0O.o..Tag is oOO_O)
					{
						this.o0O_oO_OO0O.o..O.oooO___OO.(((oOO_O)this.o0O_oO_OO0O.o..Tag).o00o0_O_.____.(), text, true);
						return;
					}
					if (this.o0O_oO_OO0O.o..Tag is IMBuddy)
					{
						IMBuddy imbuddy = (IMBuddy)this.o0O_oO_OO0O.o..Tag;
						if (Operators.CompareString(imbuddy.Name, "[System]", true) != 0)
						{
							if (imbuddy.OnLine)
							{
								this.o0O_oO_OO0O.o..O000o._0_. = this.o0O_oO_OO0O.o..O000o._0_. + 1;
								this.o0O_oO_OO0O.o..O.Oo0OO00..Add(this.o0O_oO_OO0O.o..O000o._0_., new OOo(imbuddy, text));
								if (Control.ModifierKeys == Keys.Control)
								{
									this.o0O_oO_OO0O.o..Send(imbuddy.Name, string.Concat(new string[]
									{
										"={",
										text,
										"\u0004",
										this.o0O_oO_OO0O.o..O000o._0_..ToString(),
										"}="
									}), true, true);
								}
								else
								{
									this.o0O_oO_OO0O.o..Send(imbuddy.Name, string.Concat(new string[]
									{
										"={",
										text,
										"\u0004",
										this.o0O_oO_OO0O.o..O000o._0_..ToString(),
										"}="
									}), true, false);
								}
							}
							else
							{
								this.o0O_oO_OO0O.o..Send(imbuddy.Name, "={" + text + "}=", true, false);
							}
							this.o0O_oO_OO0O.o..O.oooO___OO.(imbuddy.Name, text, 2, 1, null);
						}
					}
				}
			}
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x0008B960 File Offset: 0x00089B60
		private void <<EMPTY_NAME>>()
		{
			string text = ((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).o0_O._o_0_0O0.();
			bool flag;
			try
			{
				foreach (object obj in this.oO0o0o.O_0o.().Pages[0].Links)
				{
					C1TopicLink c1TopicLink = (C1TopicLink)obj;
					if ((c1TopicLink.Tag is OOO_0 && Operators.CompareString(((OOO_0)c1TopicLink.Tag).o0.o_O_Oo_00o_.(), text, true) == 0) || (c1TopicLink.Tag is oOO_O && Operators.CompareString(((oOO_O)c1TopicLink.Tag).o00o0_O_.____.(), text, true) == 0))
					{
						if (this.o0O_oO_OO0O.o. != null)
						{
							if (this.o0O_oO_OO0O.o..Tag is IMBuddy)
							{
								this.o0O_oO_OO0O.o..Text = ((IMBuddy)this.o0O_oO_OO0O.o..Tag).SimpleName;
							}
							else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
							{
								this.o0O_oO_OO0O.o..Text = ((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).OOO.0___oO.();
							}
						}
						this.o0O_oO_OO0O.o. = c1TopicLink;
						this.o0O_oO_OO0O.o..Text = ((IMBuddy)this.o0O_oO_OO0O.o..Tag).SimpleName + "←";
						this.oO0o0o.O_0o.().SelectedIndex = 0;
						flag = true;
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
			if (!flag)
			{
				IMBuddy imbuddy;
				if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(text))
				{
					imbuddy = this.o0O_oO_OO0O.o..oOo_o____o.o.[text];
				}
				else
				{
					if (!this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(text))
					{
						return;
					}
					imbuddy = this.o0O_oO_OO0O.o..oOo_o____o.o.[text];
				}
				C1TopicLink c1TopicLink2 = new C1TopicLink();
				c1TopicLink2.ImageIndex = 9;
				c1TopicLink2.Tag = imbuddy;
				c1TopicLink2.Text = imbuddy.SimpleName + "←";
				this.oO0o0o.O_0o.().Pages[0].Links.Add(c1TopicLink2);
				this.oO0o0o.O_0o.().SelectedIndex = 0;
				this.o0O_oO_OO0O.o..Text = imbuddy.SimpleName;
				this.o0O_oO_OO0O.o. = c1TopicLink2;
				if (!this.oO0o0o.O_0o.().Pages[0].PageVisible)
				{
					this.oO0o0o.O_0o.().Pages[0].PageVisible = true;
				}
			}
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x0008BBEC File Offset: 0x00089DEC
		internal void <<EMPTY_NAME>>(o0oOooOO00o0 A_0, DataRow A_1)
		{
			if (A_0.Tag == null)
			{
				A_0.Tag = new Dictionary<int, int>();
			}
			A_0.Rows.Count = A_0.Rows.Count + 1;
			DateTime dateTime = Conversions.ToDate(A_1["Time"]);
			if (DateTime.Compare(dateTime.Date.Date, A_0.O0oo_.O_0.().Date) != 0 || A_0.Rows.Count == 1)
			{
				A_0[A_0.Rows.Count - 1, 1] = Strings.Format(dateTime, "yyyy年M月d日");
				A_0.Rows[A_0.Rows.Count - 1].Style = A_0.Styles["Date"];
				A_0.O0oo_.O_0.(dateTime);
			}
			else if (A_0.Rows.Count == 1)
			{
				A_0.Rows[A_0.Rows.Count - 1].Height = 8;
			}
			else
			{
				A_0.Rows[A_0.Rows.Count - 1].Height = 3;
			}
			A_0.Rows[A_0.Rows.Count - 1].UserData = "0";
			string text = A_1["Content"].ToString();
			if (text.StartsWith("\u0002(") && text.EndsWith(")\u0002"))
			{
				A_0.AddItem("\t" + Strings.Format(RuntimeHelpers.GetObjectValue(A_1["Time"]), "HH:mm:ss"));
				A_0.SetCellImage(A_0.Rows.Count - 1, 1, this.o0_O000O0.OO00.().Images["info"]);
			}
			else if (text.StartsWith("\u0002{") && text.EndsWith("}\u0002"))
			{
				A_0.AddItem("\t" + Strings.Format(RuntimeHelpers.GetObjectValue(A_1["Time"]), "HH:mm:ss"));
				A_0.SetCellImage(A_0.Rows.Count - 1, 1, this.o0_O000O0.OO00.().Images["Cancel"]);
			}
			else if (text.StartsWith("\u0002[") && text.EndsWith("]\u0002"))
			{
				A_0.AddItem("\t" + Strings.Format(RuntimeHelpers.GetObjectValue(A_1["Time"]), "HH:mm:ss"));
				A_0.SetCellImage(A_0.Rows.Count - 1, 1, this.o0_O000O0.OO00.().Images["ok"]);
			}
			else if (text.StartsWith("\u0002/") && text.EndsWith("\\\u0002"))
			{
				A_0.AddItem("\t" + Strings.Format(RuntimeHelpers.GetObjectValue(A_1["Time"]), "HH:mm:ss"));
				A_0.SetCellImage(A_0.Rows.Count - 1, 1, this.o0_O000O0.OO00.().Images["Cancel"]);
			}
			else if (Operators.CompareString(text, "", true) > 0 && text.StartsWith("\u0002<?") && text.EndsWith("?>"))
			{
				A_0.AddItem("\t" + Strings.Format(RuntimeHelpers.GetObjectValue(A_1["Time"]), "HH:mm:ss"));
				A_0.SetCellImage(A_0.Rows.Count - 1, 1, this.o0_O000O0.OO00.().Images["ok"]);
			}
			else if (text.StartsWith("\u0002|") && text.EndsWith("|\u0002"))
			{
				A_0.AddItem("\t" + Strings.Format(RuntimeHelpers.GetObjectValue(A_1["Time"]), "HH:mm:ss"));
				A_0.SetCellImage(A_0.Rows.Count - 1, 1, this.o0_O000O0.OO00.().Images["ok"]);
			}
			else if (!text.StartsWith("\u0002<") || !text.EndsWith(">\u0002"))
			{
				if (Operators.CompareString(A_1["Type"].ToString(), "1", true) == 0)
				{
					if (A_1.IsNull("MeetingSender"))
					{
						string text2 = A_1["Name"].ToString();
						if (Operators.CompareString(text2, "[System]", true) == 0)
						{
							text2 = "系统";
						}
						if (this.o0O_oO_OO0O.o..Buddies.Contains(text2) && this.o0O_oO_OO0O.o..Buddies[text2].FromWeChat)
						{
							text2 = this.o0O_oO_OO0O.o..Buddies[text2].SimpleName;
						}
						A_0.AddItem("\t" + text2 + " " + Strings.Format(RuntimeHelpers.GetObjectValue(A_1["Time"]), "HH:mm:ss"));
					}
					else
					{
						A_0.AddItem("\t" + A_1["MeetingSender"].ToString() + " " + Strings.Format(RuntimeHelpers.GetObjectValue(A_1["Time"]), "HH:mm:ss"));
					}
				}
				else if (A_1.IsNull("MeetingSender"))
				{
					A_0.AddItem("\t" + this.o0O_oO_OO0O.o..UserName + " " + Strings.Format(RuntimeHelpers.GetObjectValue(A_1["Time"]), "HH:mm:ss"));
				}
				else
				{
					A_0.AddItem("\t" + A_1["MeetingSender"].ToString() + " " + Strings.Format(RuntimeHelpers.GetObjectValue(A_1["Time"]), "HH:mm:ss"));
				}
			}
			A_0.Rows[A_0.Rows.Count - 1].UserData = "1";
			if (!A_0.oO0.o0..ContainsKey(A_0.Rows.Count - 1))
			{
				A_0.oO0.o0..Add(A_0.Rows.Count - 1, A_1);
			}
			A_0.Rows.Count = A_0.Rows.Count + 1;
			bool flag;
			bool flag3;
			if (Operators.CompareString(text, "", true) > 0 && text.StartsWith("\u0002=[") && text.EndsWith("]="))
			{
				text = O00O0_oo_.Ooo_Oo.O0ooO.() + "faces\\" + text.Substring(3, text.Length - 5);
				if (OO_00oOO.FileSys.FileExists(text))
				{
					A_0.SetCellImage(A_0.Rows.Count - 1, 1, OO_00oOO.GetImage(text));
				}
				else
				{
					A_0[A_0.Rows.Count - 1, 1] = A_1["Content"].ToString();
				}
			}
			else if (Operators.CompareString(text, "", true) > 0 && text.StartsWith("\u0002=(") && text.EndsWith(")="))
			{
				text = text.Substring(3, text.Length - 5);
				if (Operators.CompareString(text, "fail.png", true) != 0)
				{
					if (Operators.CompareString(A_1["Type"].ToString(), "1", true) == 0)
					{
						text = OO_00oOO.ProjectPath + "QQClient\\ReceivedFiles\\" + text;
					}
					else
					{
						text = OO_00oOO.ProjectPath + "QQClient\\CaptureFiles\\" + text;
					}
					if (!OO_00oOO.FileSys.FileExists(text))
					{
						text = "fail.png";
					}
				}
				while (A_0.O0oo_.O_0..ContainsKey(A_0.Rows.Count - 1))
				{
					A_0.Rows.Count = A_0.Rows.Count + 1;
					A_0.Rows[A_0.Rows.Count - 1].Visible = false;
				}
				A_0.SetCellImage(A_0.Rows.Count - 1, 1, OO_00oOO.GetImage(text));
				A_0.O0oo_.O_0..Add(A_0.Rows.Count - 1, text);
			}
			else
			{
				if (Operators.CompareString(text, "", true) > 0 && text.StartsWith("\u0002=?") && text.EndsWith("?="))
				{
					flag = true;
					string text3 = text.Substring(3, text.Length - 5);
					A_0[A_0.Rows.Count - 1, 1] = "正在加载.";
					A_0.Rows[A_0.Rows.Count - 1].Style = A_0.Styles["Loading"];
					((Dictionary<int, int>)A_0.Tag).Add(Conversions.ToInteger(A_1["_Identify"]), A_0.Rows.Count - 1);
					if (Operators.CompareString(A_1.RowError, "1", true) == 0)
					{
						goto IL_1337;
					}
					A_1.RowError = "1";
					object[] array = new object[4];
					array[0] = text3;
					if (this.o0O_oO_OO0O.o..Tag is IMBuddy)
					{
						array[1] = (IMBuddy)this.o0O_oO_OO0O.o..Tag;
					}
					else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
					{
						string key = ((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).o0_O._o_0_0O0.();
						if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(key))
						{
							array[1] = this.o0O_oO_OO0O.o..oOo_o____o.o.[key];
						}
						else if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(key))
						{
							array[1] = this.o0O_oO_OO0O.o..oOo_o____o.o.[key];
						}
						else
						{
							array[1] = null;
						}
					}
					else
					{
						array[1] = null;
					}
					array[2] = A_1;
					array[3] = SendTypeEnum.Capture;
					int item = Conversions.ToInteger(A_1["_Identify"]);
					object oOo_o____o.o. = this.o0O_oO_OO0O.o..oOo_o____o.o.;
					lock (oOo_o____o.o.)
					{
						if (!this.o0O_oO_OO0O.o..oOo_o____o.o..Contains(item))
						{
							this.o0O_oO_OO0O.o..O0o0__0__OO._..Add(array);
							this.o0O_oO_OO0O.o..oOo_o____o.o..Add(item);
						}
						goto IL_1337;
					}
				}
				if (text.StartsWith("\u0002(") && text.EndsWith(")\u0002"))
				{
					A_0[A_0.Rows.Count - 1, 1] = text.Substring(2, text.Length - 4);
					flag3 = true;
				}
				else if (text.StartsWith("\u0002{") && text.EndsWith("}\u0002"))
				{
					A_0[A_0.Rows.Count - 1, 1] = text.Substring(2, text.Length - 4);
					flag3 = true;
				}
				else if (text.StartsWith("\u0002[") && text.EndsWith("]\u0002"))
				{
					A_0[A_0.Rows.Count - 1, 1] = text.Substring(2, text.Length - 4);
					flag3 = true;
				}
				else if (text.StartsWith("\u0002<") && text.EndsWith(">\u0002"))
				{
					text = text.Substring(2, text.Length - 4);
					string[] array2 = text.Split(new char[]
					{
						'\t'
					});
					if (array2.Length == 2)
					{
						A_0.SetCellImage(A_0.Rows.Count - 1, 1, O0_0_O__.oO.0oO_0O.(Path.GetExtension(array2[0])));
						text = OO_00oOO.FileSys.GetName(array2[0]) + "\r\n" + array2[1];
						A_0[A_0.Rows.Count - 1, 1] = text;
					}
					A_0.O0oo_.O_0..Add(A_0.Rows.Count - 1, A_1);
					flag3 = true;
				}
				else if (text.StartsWith("\u0002/") && text.EndsWith("\\\u0002"))
				{
					A_0.Rows[A_0.Rows.Count - 2].Style = A_0.Styles["System"];
					int row = A_0.Rows.Count - 1;
					A_0.Rows[A_0.Rows.Count - 1].UserData = "2";
					A_0.Rows[A_0.Rows.Count - 1].Style = A_0.Styles["System"];
					A_0.Rows.Count = A_0.Rows.Count + 1;
					A_0.Rows[A_0.Rows.Count - 1].UserData = "1";
					A_0.Rows[A_0.Rows.Count - 1].Height = 3;
					A_0.Rows.Count = A_0.Rows.Count + 1;
					text = text.Substring(2, text.Length - 4);
					if (text.StartsWith("\u0002=[") && text.EndsWith("]="))
					{
						A_0[row, 1] = "以下表情可能发送失败";
						text = O00O0_oo_.Ooo_Oo.O0ooO.() + "faces\\" + text.Substring(3, text.Length - 5);
						if (OO_00oOO.FileSys.FileExists(text))
						{
							A_0.SetCellImage(A_0.Rows.Count - 1, 1, OO_00oOO.GetImage(text));
						}
					}
					else if (text.StartsWith("\u0002=(") && text.EndsWith(")="))
					{
						A_0[row, 1] = "以下图片可能发送失败";
						text = text.Substring(3, text.Length - 5);
						text = OO_00oOO.ProjectPath + "QQClient\\CaptureFiles\\" + text;
						if (OO_00oOO.FileSys.FileExists(text))
						{
							A_0.SetCellImage(A_0.Rows.Count - 1, 1, OO_00oOO.GetImage(text));
							A_0.O0oo_.O_0..Add(A_0.Rows.Count - 1, text);
						}
					}
					else
					{
						A_0[row, 1] = "以下信息可能发送失败";
						A_0[A_0.Rows.Count - 1, 1] = text;
					}
					A_0.ooOOoO.OO0O0..Add(A_0.Rows.Count - 1, A_1);
				}
				else if (text.StartsWith("\u0002|") && text.EndsWith("|\u0002"))
				{
					A_0.Rows[A_0.Rows.Count - 2].Style = A_0.Styles["System"];
					if (A_1.IsNull("MeetingSender"))
					{
						A_0[A_0.Rows.Count - 1, 1] = "对方发来离线文件";
					}
					else
					{
						A_0[A_0.Rows.Count - 1, 1] = A_1["MeetingSender"].ToString() + "分享了文件";
					}
					A_0.Rows[A_0.Rows.Count - 1].UserData = "2";
					A_0.Rows[A_0.Rows.Count - 1].Style = A_0.Styles["System"];
					A_0.Rows.Count = A_0.Rows.Count + 1;
					A_0.Rows[A_0.Rows.Count - 1].UserData = "1";
					A_0.Rows[A_0.Rows.Count - 1].Height = 1;
					A_0.Rows.Count = A_0.Rows.Count + 1;
					text = text.Substring(2, text.Length - 4);
					string[] array3 = text.Split(new char[]
					{
						'\t'
					});
					if (array3.Length >= 2)
					{
						A_0.SetCellImage(A_0.Rows.Count - 1, 1, O0_0_O__.oO.0oO_0O.(Path.GetExtension(array3[0])));
						text = OO_00oOO.FileSys.GetName(array3[0]) + "\r\n" + array3[1];
						if (array3.Length == 3)
						{
							text = text + "\r\n" + Strings.Format(Conversions.ToDate(array3[2]), "yyyy年MM月dd日 HH:mm:ss") + "下载成功!";
						}
						A_0[A_0.Rows.Count - 1, 1] = text;
					}
					A_0.O0oo_.O_0..Add(A_0.Rows.Count - 1, A_1);
					flag3 = true;
				}
				else if (Operators.CompareString(text, "", true) > 0 && text.StartsWith("\u0002<?") && text.EndsWith("?>"))
				{
					A_0.Rows[A_0.Rows.Count - 2].Style = A_0.Styles["System"];
					if (A_1.IsNull("MeetingSender"))
					{
						A_0[A_0.Rows.Count - 1, 1] = "对方发来离线文件";
					}
					else
					{
						A_0[A_0.Rows.Count - 1, 1] = A_1["MeetingSender"].ToString() + "分享了文件";
					}
					A_0.Rows[A_0.Rows.Count - 1].UserData = "2";
					A_0.Rows[A_0.Rows.Count - 1].Style = A_0.Styles["System"];
					A_0.Rows.Count = A_0.Rows.Count + 1;
					A_0.Rows[A_0.Rows.Count - 1].UserData = "1";
					A_0.Rows[A_0.Rows.Count - 1].Height = 1;
					A_0.Rows.Count = A_0.Rows.Count + 1;
					text = text.Substring(3, text.Length - 5);
					string[] array4 = text.Split(new char[]
					{
						'\t'
					});
					bool flag4;
					if (array4.Length >= 2)
					{
						A_0.SetCellImage(A_0.Rows.Count - 1, 1, O0_0_O__.oO.0oO_0O.(Path.GetExtension(array4[0])));
						text = OO_00oOO.FileSys.GetName(array4[0]) + "\r\n" + array4[1];
						if (array4.Length == 3)
						{
							if (Operators.CompareString(array4[2], "Deleted", true) == 0)
							{
								text += "\r\n服务器已删除此离线文件,无法下载!";
								flag4 = true;
							}
							else
							{
								text = text + "\r\n" + Strings.Format(Conversions.ToDate(array4[2]), "yyyy年MM月dd日 HH:mm:ss") + "下载失败!";
							}
						}
						A_0[A_0.Rows.Count - 1, 1] = text;
					}
					if (!flag4)
					{
						A_0.Ooo.0..Add(A_0.Rows.Count - 1, A_1);
					}
					flag3 = true;
				}
				else
				{
					A_0[A_0.Rows.Count - 1, 1] = text;
					if (text.StartsWith("http://", StringComparison.CurrentCultureIgnoreCase) || text.StartsWith("https://", StringComparison.CurrentCultureIgnoreCase) || (text.StartsWith("www", StringComparison.CurrentCultureIgnoreCase) && text.Length - text.Replace(".", "").Length >= 2))
					{
						A_0.Ooo.0..Add(A_0.Rows.Count - 1, A_1);
					}
				}
			}
			IL_1337:
			A_0.Rows[A_0.Rows.Count - 1].UserData = "2";
			if (!A_0.oO0.o0..ContainsKey(A_0.Rows.Count - 1))
			{
				A_0.oO0.o0..Add(A_0.Rows.Count - 1, A_1);
			}
			if (flag3)
			{
				A_0.Rows[A_0.Rows.Count - 2].Style = A_0.Styles["System"];
				A_0.Rows[A_0.Rows.Count - 1].Style = A_0.Styles["System"];
			}
			else if (!flag)
			{
				if (Operators.CompareString(A_1["Type"].ToString(), "1", true) == 0)
				{
					A_0.Rows[A_0.Rows.Count - 2].Style = A_0.Styles["Receiver"];
					A_0.Rows[A_0.Rows.Count - 1].Style = A_0.Styles["ReceiveContent"];
				}
				else
				{
					A_0.Rows[A_0.Rows.Count - 2].Style = A_0.Styles["Sender"];
					A_0.Rows[A_0.Rows.Count - 1].Style = A_0.Styles["SendContent"];
				}
			}
			A_0.AutoSizeRow(A_0.Rows.Count - 2);
			A_0.AutoSizeRow(A_0.Rows.Count - 1);
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x0008D0F8 File Offset: 0x0008B2F8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0O_oO_OO0O.o..O__.0OO____. < 3)
			{
				object obj = null;
				object oOo_o____o.o. = this.o0O_oO_OO0O.o..oOo_o____o.o.;
				lock (oOo_o____o.o.)
				{
					if (this.o0O_oO_OO0O.o..O0o0__0__OO._..Count > 0)
					{
						obj = RuntimeHelpers.GetObjectValue(this.o0O_oO_OO0O.o..O0o0__0__OO._.[0]);
						this.o0O_oO_OO0O.o..O0o0__0__OO._..RemoveAt(0);
					}
				}
				if (obj != null)
				{
					object oOo_o____o.o.2 = this.o0O_oO_OO0O.o..oOo_o____o.o.;
					ObjectFlowControl.CheckForSyncLockOnValueType(oOo_o____o.o.2);
					lock (oOo_o____o.o.2)
					{
						this.o0O_oO_OO0O.o..O__.0OO____. = this.o0O_oO_OO0O.o..O__.0OO____. + 1;
					}
					new Thread(new ParameterizedThreadStart(this.oOoO.0.)).Start(RuntimeHelpers.GetObjectValue(obj));
				}
			}
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x0008D1F4 File Offset: 0x0008B3F4
		internal void <<EMPTY_NAME>>(object A_0)
		{
			object[] array = (object[])A_0;
			string text = array[0].ToString();
			IMBuddy imbuddy = null;
			if (array[1] != null)
			{
				imbuddy = (IMBuddy)array[1];
			}
			DataRow dataRow = (DataRow)array[2];
			SendTypeEnum sendTypeEnum = (SendTypeEnum)Conversions.ToInteger(array[3]);
			if (this.o0O_oO_OO0O.o..O0o0_0oO._. || dataRow.RowState == DataRowState.Detached)
			{
				if (sendTypeEnum != SendTypeEnum.Capture)
				{
					return;
				}
				object oOo_o____o.o. = this.o0O_oO_OO0O.o..oOo_o____o.o.;
				ObjectFlowControl.CheckForSyncLockOnValueType(oOo_o____o.o.);
				lock (oOo_o____o.o.)
				{
					this.o0O_oO_OO0O.o..O__.0OO____. = this.o0O_oO_OO0O.o..O__.0OO____. - 1;
					return;
				}
			}
			string text2 = "\v";
			UdpClient udpClient = new UdpClient(0);
			o0000O___0.ooo__O00.0.(udpClient);
			udpClient.Client.ReceiveBufferSize = 81920;
			string s = string.Concat(new string[]
			{
				"%4",
				text2,
				this.o0O_oO_OO0O.o..UserName,
				text2,
				this.o0O_oO_OO0O.o..o_o_0_oO0_.0oo.,
				text2,
				text
			});
			byte[] bytes = Encoding.Unicode.GetBytes(s);
			udpClient.Send(bytes, bytes.Length, this.o0O_oO_OO0O.o..O0o0__0__OO._.);
			DateTime now = DateTime.Now;
			try
			{
				while (DateTime.Compare(DateTime.Now, now.AddSeconds(5.0)) < 0)
				{
					if (udpClient.Available > 0)
					{
						IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
						byte[] bytes2 = udpClient.Receive(ref ipendPoint);
						int num;
						if (int.TryParse(Encoding.Unicode.GetString(bytes2), out num))
						{
							if (num == -1)
							{
								if (sendTypeEnum == SendTypeEnum.Capture)
								{
									dataRow["Content"] = "\u0002=(fail.png)=";
									this.o0O_oO_OO0O.o..oo.O__..Update(new DataRow[]
									{
										dataRow
									});
									base.Invoke(new f4.o_0Oo0o0o_O(this.o_0.O_O0.), new object[]
									{
										dataRow
									});
								}
								else
								{
									string text3 = dataRow["Content"].ToString();
									text3 = text3.Substring(3, text3.Length - 5);
									string[] array2 = text3.Split(new char[]
									{
										'\t'
									});
									text3 = string.Concat(new string[]
									{
										"\u0002<?",
										array2[0],
										"\t",
										array2[1],
										"\tDeleted?>"
									});
									dataRow["Content"] = text3;
									this.o0O_oO_OO0O.o..oo.O__..Update(new DataRow[]
									{
										dataRow
									});
									base.Invoke(new f4.o_0Oo0o0o_O(this.Oo0.oOOoo.), new object[]
									{
										dataRow
									});
								}
								udpClient.Close();
								break;
							}
							IPEndPoint ipendPoint2 = new IPEndPoint(this.o0O_oO_OO0O.o..O0o0__0__OO._..Address, num);
							bytes = Encoding.Unicode.GetBytes("Ping");
							udpClient.Send(bytes, bytes.Length, ipendPoint2);
							OoO ooO = new OoO(this.o0O_oO_OO0O.o., udpClient, ipendPoint2, OO_00oOO.FileSys.GetName(text), null, dataRow["_Identify"].ToString(), sendTypeEnum);
							ooO.o0__ooOOo__O.o.(dataRow);
							if (sendTypeEnum != SendTypeEnum.Capture && OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
							{
								OO_00oOO.BaseMainForm.Invoke(new f4.O_o_O0(this.Oo0.oOOoo.), new object[]
								{
									imbuddy,
									text,
									ooO
								});
							}
							object ooooO._o0_. = this.o0O_oO_OO0O.o..OOooO._o0_.;
							lock (ooooO._o0_.)
							{
								this.o0O_oO_OO0O.o..OOooO._o0_..Add(ooO.O_OO0.0.(), ooO);
							}
							bool flag3 = true;
							ooO.O0_.Oo0OOO.();
							break;
						}
					}
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				bool flag3;
				if (!flag3 && sendTypeEnum == SendTypeEnum.Capture)
				{
					object oOo_o____o.o.2 = this.o0O_oO_OO0O.o..oOo_o____o.o.;
					ObjectFlowControl.CheckForSyncLockOnValueType(oOo_o____o.o.2);
					lock (oOo_o____o.o.2)
					{
						this.o0O_oO_OO0O.o..O__.0OO____. = this.o0O_oO_OO0O.o..O__.0OO____. - 1;
					}
				}
				if (dataRow != null)
				{
					int item = Conversions.ToInteger(dataRow["_Identify"]);
					object o.ooooO0oO. = this.o0O_oO_OO0O.o..O.ooooO0oO.;
					lock (o.ooooO0oO.)
					{
						if (this.o0O_oO_OO0O.o..O.ooooO0oO..Contains(item))
						{
							this.o0O_oO_OO0O.o..O.ooooO0oO..Remove(item);
						}
					}
				}
			}
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x0008D714 File Offset: 0x0008B914
		private void <<EMPTY_NAME>>(IMBuddy A_0, string A_1, OoO A_2)
		{
			oO0oooOo oO0oooOo = new oO0oooOo(this.o0O_oO_OO0O.o., A_0, A_1, A_2.O_OO0.0.());
			oO0oooOo.o__.o_O_. = true;
			oO0oooOo.O0o0._00__O0_o.().Text = OO_00oOO.FileSys.GetName(A_1);
			oO0oooOo.o_____.o.().Visible = false;
			if (this.o0O_oO_OO0O.o..oOo_o____o.o. == null)
			{
				this.o0O_oO_OO0O.o..oOo_o____o.o. = new O\u3002\u3002\u3002(this.o0O_oO_OO0O.o.);
				this.o0O_oO_OO0O.o..oOo_o____o.o..Owner = OO_00oOO.BaseMainForm;
			}
			this.o0O_oO_OO0O.o..oOo_o____o.o..ooO.0O.(oO0oooOo);
			this.o0O_oO_OO0O.o..oOo_o____o.o..Show();
			A_2.O00_00O_.Oo. = oO0oooOo;
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x0008D7C0 File Offset: 0x0008B9C0
		private void <<EMPTY_NAME>>(DataRow A_0)
		{
			foreach (C1FlexGrid c1FlexGrid in new C1FlexGrid[]
			{
				this.o0O_oO_OO0O.o..OOooO._o0_..Oo_.oOoo00_.(),
				this.o0O_oO_OO0O.o..OOooO._o0_..oO0o0o.O_0o.()
			})
			{
				if (c1FlexGrid.Tag != null)
				{
					Dictionary<int, int> dictionary = (Dictionary<int, int>)c1FlexGrid.Tag;
					int key = Conversions.ToInteger(A_0["_Identify"]);
					if (dictionary.ContainsKey(key))
					{
						int row = dictionary[key];
						dictionary.Remove(key);
						c1FlexGrid[row, 1] = null;
						c1FlexGrid.SetCellImage(row, 1, OO_00oOO.GetImage("fail.png"));
						c1FlexGrid.AutoSizeRow(row);
					}
				}
			}
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x0008D874 File Offset: 0x0008BA74
		private void <<EMPTY_NAME>>(DataRow A_0)
		{
			foreach (o0oOooOO00o0 o0oOooOO00o in new o0oOooOO00o0[]
			{
				this.o0O_oO_OO0O.o..OOooO._o0_..Oo_.oOoo00_.(),
				this.o0O_oO_OO0O.o..OOooO._o0_..oO0o0o.O_0o.()
			})
			{
				try
				{
					foreach (int num in o0oOooOO00o.Ooo.0..Keys)
					{
						if (o0oOooOO00o.Ooo.0.[num] == A_0)
						{
							string text = A_0["Content"].ToString();
							text = text.Substring(3, text.Length - 5);
							string[] array2 = text.Split(new char[]
							{
								'\t'
							});
							text = array2[0] + "\r\n" + array2[1] + "\r\n服务器已删除此离线文件，无法下载！";
							o0oOooOO00o[num, 1] = text;
							o0oOooOO00o.AutoSizeRow(num);
							if (this.O0._0O0__O.().Visible && this.O0._0O0__O.().Parent == o0oOooOO00o && Conversions.ToInteger(this.O0._0O0__O.().Tag) == num)
							{
								this.O0._0O0__O.().Visible = false;
							}
						}
					}
				}
				finally
				{
					Dictionary<int, DataRow>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x0008D9C4 File Offset: 0x0008BBC4
		internal void <<EMPTY_NAME>>()
		{
			if (this.o0O_oO_OO0O.o..TopicBar == this.oO0o0o.O_0o.() && this.o0O_oO_OO0O.o..TopicPage.Index != 0)
			{
				IMBuddy imbuddy = (IMBuddy)this.o0O_oO_OO0O.o..Tag;
				C1TopicLink c1TopicLink = this.oO0o0o.O_0o.().Pages[0].FindLinkByTag(RuntimeHelpers.GetObjectValue(this.o0O_oO_OO0O.o..Tag));
				if (c1TopicLink == null)
				{
					c1TopicLink = new C1TopicLink();
					c1TopicLink.Tag = RuntimeHelpers.GetObjectValue(this.o0O_oO_OO0O.o..Tag);
					c1TopicLink.Text = imbuddy.SimpleName + "←";
					if (imbuddy.FromWeChat)
					{
						c1TopicLink.ImageIndex = 20;
					}
					else if (imbuddy.OnLine)
					{
						c1TopicLink.ImageIndex = 0;
					}
					else
					{
						c1TopicLink.ImageIndex = 1;
					}
					this.oO0o0o.O_0o.().Pages[0].Links.Add(c1TopicLink);
					if (!this.oO0o0o.O_0o.().Pages[0].PageVisible)
					{
						this.oO0o0o.O_0o.().Pages[0].PageVisible = true;
					}
				}
				else
				{
					c1TopicLink.Text = ((IMBuddy)c1TopicLink.Tag).SimpleName + "←";
				}
				this.o0O_oO_OO0O.o..Text = imbuddy.SimpleName;
				this.o0O_oO_OO0O.o. = c1TopicLink;
			}
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x0008DB1C File Offset: 0x0008BD1C
		private void <<EMPTY_NAME>>(object A_0, RangeEventArgs A_1)
		{
			try
			{
				if (this.ooOOO_O__O._.().Visible && this.ooOOO_O__O._.().Parent == A_0)
				{
					o0oOooOO00o0 o0oOooOO00o = (o0oOooOO00o0)A_0;
					int index = Conversions.ToInteger(this.ooOOO_O__O._.().Tag);
					int x = o0oOooOO00o.Width - this.ooOOO_O__O._.().Width - Conversions.ToInteger(Interaction.IIf(o0oOooOO00o.ScrollBarsVisible == ScrollBars.Vertical, SystemInformation.VerticalScrollBarWidth, 0));
					int y = o0oOooOO00o.Rows[index].Bottom - this.ooOOO_O__O._.().Height + o0oOooOO00o.ScrollPosition.Y;
					this.ooOOO_O__O._.().Location = new Point(x, y);
				}
				if (this.o._o0O_oO.().Visible && this.o._o0O_oO.().Parent == A_0)
				{
					o0oOooOO00o0 o0oOooOO00o2 = (o0oOooOO00o0)A_0;
					int index2 = Conversions.ToInteger(this.o._o0O_oO.().Tag);
					int x2 = o0oOooOO00o2.Width - this.o._o0O_oO.().Width - Conversions.ToInteger(Interaction.IIf(o0oOooOO00o2.ScrollBarsVisible == ScrollBars.Vertical, SystemInformation.VerticalScrollBarWidth, 0));
					int y2 = o0oOooOO00o2.Rows[index2].Top - this.o._o0O_oO.().Height + o0oOooOO00o2.ScrollPosition.Y - 5;
					this.o._o0O_oO.().Location = new Point(x2, y2);
				}
				if (this.O0._0O0__O.().Visible && this.O0._0O0__O.().Parent == A_0)
				{
					o0oOooOO00o0 o0oOooOO00o3 = (o0oOooOO00o0)A_0;
					int index3 = Conversions.ToInteger(this.O0._0O0__O.().Tag);
					int x3 = o0oOooOO00o3.Width - this.O0._0O0__O.().Width - Conversions.ToInteger(Interaction.IIf(o0oOooOO00o3.ScrollBarsVisible == ScrollBars.Vertical, SystemInformation.VerticalScrollBarWidth, 0));
					int y3 = o0oOooOO00o3.Rows[index3].Bottom - this.O0._0O0__O.().Height + o0oOooOO00o3.ScrollPosition.Y;
					this.O0._0O0__O.().Location = new Point(x3, y3);
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x0008DD8C File Offset: 0x0008BF8C
		private void <<EMPTY_NAME>>(object A_0, RangeEventArgs A_1)
		{
			try
			{
				this.ooOOO_O__O._.().Visible = false;
				this.O0._0O0__O.().Visible = false;
				this.o._o0O_oO.().Visible = false;
				o0oOooOO00o0 o0oOooOO00o = (o0oOooOO00o0)A_0;
				int num = o0oOooOO00o.Selection.TopRow;
				int num2 = o0oOooOO00o.Selection.BottomRow;
				if (num >= 0 && num2 >= 0 && o0oOooOO00o.Rows[num].UserData != null && o0oOooOO00o.Rows[num2].UserData != null)
				{
					if (Operators.CompareString(o0oOooOO00o.Rows[num].UserData.ToString(), "2", true) == 0)
					{
						num--;
					}
					if (Operators.CompareString(o0oOooOO00o.Rows[num2].UserData.ToString(), "1", true) == 0)
					{
						num2++;
					}
					if (num != o0oOooOO00o.Selection.TopRow || num2 != o0oOooOO00o.Selection.BottomRow)
					{
						o0oOooOO00o.Select(num, 1, num2, 1);
						return;
					}
				}
				if (o0oOooOO00o.O0oo_.O_0..ContainsKey(num2))
				{
					o0oOooOO00o.BeginUpdate();
					int x = o0oOooOO00o.Width - this.ooOOO_O__O._.().Width - Conversions.ToInteger(Interaction.IIf(o0oOooOO00o.ScrollBarsVisible == ScrollBars.Vertical, SystemInformation.VerticalScrollBarWidth, 0));
					int y = o0oOooOO00o.Rows[num2].Bottom - this.ooOOO_O__O._.().Height + o0oOooOO00o.ScrollPosition.Y;
					this.ooOOO_O__O._.().Location = new Point(x, y);
					this.ooOOO_O__O._.().Tag = num2;
					this.ooOOO_O__O._.().Anchor = AnchorStyles.Right;
					o0oOooOO00o.Controls.Add(this.ooOOO_O__O._.());
					this.ooOOO_O__O._.().Visible = true;
					o0oOooOO00o.EndUpdate();
				}
				if (o0oOooOO00o.ooOOoO.OO0O0..ContainsKey(num2))
				{
					o0oOooOO00o.BeginUpdate();
					int x2 = o0oOooOO00o.Width - this.o._o0O_oO.().Width - Conversions.ToInteger(Interaction.IIf(o0oOooOO00o.ScrollBarsVisible == ScrollBars.Vertical, SystemInformation.VerticalScrollBarWidth, 0));
					int y2 = o0oOooOO00o.Rows[num2].Top - this.o._o0O_oO.().Height + o0oOooOO00o.ScrollPosition.Y - 5;
					this.o._o0O_oO.().Location = new Point(x2, y2);
					this.o._o0O_oO.().Tag = num2;
					this.o._o0O_oO.().Anchor = AnchorStyles.Right;
					o0oOooOO00o.Controls.Add(this.o._o0O_oO.());
					this.o._o0O_oO.().Visible = true;
					o0oOooOO00o.EndUpdate();
				}
				if (o0oOooOO00o.Ooo.0..ContainsKey(num2))
				{
					o0oOooOO00o.BeginUpdate();
					int x3 = o0oOooOO00o.Width - this.O0._0O0__O.().Width - Conversions.ToInteger(Interaction.IIf(o0oOooOO00o.ScrollBarsVisible == ScrollBars.Vertical, SystemInformation.VerticalScrollBarWidth, 0));
					int y3 = o0oOooOO00o.Rows[num2].Bottom - this.O0._0O0__O.().Height + o0oOooOO00o.ScrollPosition.Y;
					this.O0._0O0__O.().Location = new Point(x3, y3);
					this.O0._0O0__O.().Tag = num2;
					this.O0._0O0__O.().Anchor = AnchorStyles.Right;
					string text = o0oOooOO00o.Ooo.0.[num2]["Content"].ToString();
					bool flag;
					if (text.StartsWith("http://", StringComparison.CurrentCultureIgnoreCase) || text.StartsWith("https://", StringComparison.CurrentCultureIgnoreCase) || text.EndsWith(".com", StringComparison.CurrentCultureIgnoreCase) || text.EndsWith(".cn", StringComparison.CurrentCultureIgnoreCase) || text.EndsWith(".net", StringComparison.CurrentCultureIgnoreCase))
					{
						flag = true;
					}
					if (this.o0O_oO_OO0O.o..O.ooooO0oO..Contains(Conversions.ToInteger(o0oOooOO00o.Ooo.0.[num2]["_Identify"])))
					{
						this.Oooo.__00_O0O_.().Text = "下载中...";
						this.Oooo.__00_O0O_.().Cursor = Cursors.Default;
					}
					else if (flag)
					{
						this.Oooo.__00_O0O_.().Text = "打开";
						this.Oooo.__00_O0O_.().Cursor = Cursors.Hand;
					}
					else
					{
						this.Oooo.__00_O0O_.().Text = "下载";
						this.Oooo.__00_O0O_.().Cursor = Cursors.Hand;
					}
					o0oOooOO00o.Controls.Add(this.O0._0O0__O.());
					this.O0._0O0__O.().Visible = true;
					o0oOooOO00o.EndUpdate();
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x0008E24C File Offset: 0x0008C44C
		private void <<EMPTY_NAME>>(object A_0, BeforeMouseDownEventArgs A_1)
		{
			try
			{
				C1FlexGrid c1FlexGrid = (C1FlexGrid)A_0;
				int mouseRow = c1FlexGrid.MouseRow;
				if (mouseRow >= 0 && (c1FlexGrid.Rows[mouseRow].UserData == null || Operators.CompareString(c1FlexGrid.Rows[mouseRow].UserData.ToString(), "0", true) == 0))
				{
					A_1.Cancel = true;
					c1FlexGrid.Focus();
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x0008E2DC File Offset: 0x0008C4DC
		private void <<EMPTY_NAME>>()
		{
			if (this.ooOOO_O__O._.().Parent == this.Oo_.oOoo00_.())
			{
				this.ooOOO_O__O._.().Visible = false;
				this.ooOOO_O__O._.().Parent.Controls.Remove(this.ooOOO_O__O._.());
			}
			if (this.O0._0O0__O.().Parent == this.Oo_.oOoo00_.())
			{
				this.O0._0O0__O.().Visible = false;
				this.O0._0O0__O.().Parent.Controls.Remove(this.O0._0O0__O.());
			}
			string text;
			if (this.o0O_oO_OO0O.o..Tag is OOO_0)
			{
				text = ((OOO_0)this.o0O_oO_OO0O.o..Tag).o0.o_O_Oo_00o_.();
			}
			else if (this.o0O_oO_OO0O.o..Tag is oOO_O)
			{
				text = ((oOO_O)this.o0O_oO_OO0O.o..Tag).o00o0_O_.____.();
			}
			else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
			{
				text = ((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).o0_O._o_0_0O0.();
			}
			else
			{
				text = ((IMBuddy)this.o0O_oO_OO0O.o..Tag).Name;
			}
			DataTable oo.O__. = this.o0O_oO_OO0O.o..oo.O__.;
			o0oOooOO00o0 o0oOooOO00o = this.Oo_.oOoo00_.();
			if (o0oOooOO00o.Tag == null)
			{
				o0oOooOO00o.Tag = new Dictionary<int, int>();
			}
			((Dictionary<int, int>)o0oOooOO00o.Tag).Clear();
			o0oOooOO00o.O0oo_.O_0..Clear();
			o0oOooOO00o.Ooo.0..Clear();
			o0oOooOO00o.O0oo_.O_0..Clear();
			o0oOooOO00o.ooOOoO.OO0O0..Clear();
			o0oOooOO00o.oO0.o0..Clear();
			DataRow[] array = this.o0O_oO_OO0O.o..oo.O__..Select("[Name] = '" + text + "'", "Time");
			if (array.Length != 0)
			{
				o0oOooOO00o.BeginUpdate();
				foreach (DataRow dataRow in array)
				{
					this.O__o0o.__.(o0oOooOO00o, dataRow);
					if (Operators.CompareString(dataRow["Read"].ToString(), "0", true) == 0)
					{
						dataRow["Read"] = 1;
					}
				}
				o0oOooOO00o.EndUpdate();
				this.o0O_oO_OO0O.o..oo.O__..Update(array);
				o0oOooOO00o.ShowCell(o0oOooOO00o.Rows.Count - 1, 0);
				o0oOooOO00o.Row = -1;
				if (this.o0O_oO_OO0O.o..Tag is IMBuddy)
				{
					((IMBuddy)this.o0O_oO_OO0O.o..Tag).O_o000o._. = 0;
					return;
				}
				if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(text))
				{
					this.o0O_oO_OO0O.o..oOo_o____o.o.[text].O_o000o._. = 0;
				}
				if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(text))
				{
					this.o0O_oO_OO0O.o..oOo_o____o.o.[text].O_o000o._. = 0;
				}
			}
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x0008E598 File Offset: 0x0008C798
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0O_oO_OO0O.o. == null)
			{
				this.o0O_oO_OO0O.o. = new O\u3000\u3002(this);
				this.o0O_oO_OO0O.o..Owner = OO_00oOO.BaseMainForm;
			}
			int y = this.OOO0OO0.O.().Top - this.o0O_oO_OO0O.o..Height;
			int left = this.OOO0OO0.O.().Left;
			Point point = new Point(left, y);
			point = this.o._o0O_oO.().Panel2.PointToScreen(point);
			this.o0O_oO_OO0O.o..Location = point;
			this.o0O_oO_OO0O.o..Show();
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x0008E61F File Offset: 0x0008C81F
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo.0O0O0_0.().Show(this.Oo.0OOO.(), new Point(0, this.Oo.0OOO.().Height));
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x0008E643 File Offset: 0x0008C843
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.Oooo.__00_O0O_.().Show(this.OOOoo.0oo__o0_.(), new Point(0, this.OOOoo.0oo__o0_.().Height));
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x0008E668 File Offset: 0x0008C868
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = this.Oo_.oOoo00_.().Styles["SendContent"].Font;
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				this.Oo_.oOoo00_.().Styles["SendContent"].Font = fontDialog.Font;
				this.oO0o0o.O_0o.().Styles["SendContent"].Font = fontDialog.Font;
				this.Oo_.oOoo00_.().AutoSizeRows();
				this.oO0o0o.O_0o.().AutoSizeRows();
				this.OOO00____oo.O.().Font = this.Oo_.oOoo00_.().Styles["SendContent"].Font;
			}
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x0008E720 File Offset: 0x0008C920
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = this.Oo_.oOoo00_.().Styles["ReceiveContent"].Font;
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				this.Oo_.oOoo00_.().Styles["ReceiveContent"].Font = fontDialog.Font;
				this.oO0o0o.O_0o.().Styles["ReceiveContent"].Font = fontDialog.Font;
				this.Oo_.oOoo00_.().AutoSizeRows();
				this.oO0o0o.O_0o.().AutoSizeRows();
			}
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x0008E7B4 File Offset: 0x0008C9B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			ColorDialog colorDialog = new ColorDialog();
			colorDialog.Color = this.Oo_.oOoo00_.().Styles["SendContent"].ForeColor;
			if (colorDialog.ShowDialog() == DialogResult.OK)
			{
				this.Oo_.oOoo00_.().Styles["SendContent"].ForeColor = colorDialog.Color;
				this.oO0o0o.O_0o.().Styles["SendContent"].ForeColor = colorDialog.Color;
				this.OOO00____oo.O.().ForeColor = this.Oo_.oOoo00_.().Styles["SendContent"].ForeColor;
			}
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x0008E858 File Offset: 0x0008CA58
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			ColorDialog colorDialog = new ColorDialog();
			colorDialog.Color = this.Oo_.oOoo00_.().Styles["ReceiveContent"].ForeColor;
			if (colorDialog.ShowDialog() == DialogResult.OK)
			{
				this.Oo_.oOoo00_.().Styles["ReceiveContent"].ForeColor = colorDialog.Color;
				this.oO0o0o.O_0o.().Styles["ReceiveContent"].ForeColor = colorDialog.Color;
			}
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x0008E8D4 File Offset: 0x0008CAD4
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			this.O__0ooo.o. = false;
			Application.Idle -= this.o_.0O.;
			string text = O__OO0__O.O.__.(new IMFontProperty(this.Oo_.oOoo00_.().Styles["SendContent"], this.Oo_.oOoo00_.().Styles["ReceiveContent"]), false, '\v', false);
			OO_00oOO.FileSys.WriteAllText(OO_00oOO.ProjectPath + "QQClient\\" + this.o0O_oO_OO0O.o..UserName + ".cfg", text, false);
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x0008E960 File Offset: 0x0008CB60
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0O_oO_OO0O.o. != null)
			{
				if (this.o0O_oO_OO0O.o..TopicBar == this.oO0o0o.O_0o.() && this.o0O_oO_OO0O.o..TopicPage != this.oO0o0o.O_0o.().Pages[0])
				{
					C1TopicLink c1TopicLink = this.oO0o0o.O_0o.().Pages[0].FindLinkByTag(RuntimeHelpers.GetObjectValue(this.o0O_oO_OO0O.o..Tag));
					if (c1TopicLink == null)
					{
						return;
					}
					this.o0O_oO_OO0O.o..Text = ((IMBuddy)this.o0O_oO_OO0O.o..Tag).SimpleName;
					this.o0O_oO_OO0O.o. = c1TopicLink;
				}
				else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
				{
					string key = ((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).o0_O._o_0_0O0.();
					IMBuddy imbuddy = null;
					if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(key))
					{
						imbuddy = this.o0O_oO_OO0O.o..oOo_o____o.o.[key];
					}
					if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(key))
					{
						imbuddy = this.o0O_oO_OO0O.o..oOo_o____o.o.[key];
					}
					if (imbuddy == null)
					{
						return;
					}
					C1TopicLink c1TopicLink2 = this.oO0o0o.O_0o.().Pages[0].FindLinkByTag(imbuddy);
					if (c1TopicLink2 == null)
					{
						return;
					}
					this.o0O_oO_OO0O.o..Text = imbuddy.SimpleName;
					this.o0O_oO_OO0O.o. = c1TopicLink2;
				}
				int num = this.o0O_oO_OO0O.o..Index;
				if (Operators.CompareString(((IMBuddy)this.o0O_oO_OO0O.o..Tag).Name, "[System]", true) != 0)
				{
					DataTable oo.O__. = this.o0O_oO_OO0O.o..oo.O__.;
					string str;
					if (this.o0O_oO_OO0O.o..Tag is OOO_0)
					{
						str = ((OOO_0)this.o0O_oO_OO0O.o..Tag).o0.o_O_Oo_00o_.();
					}
					else if (this.o0O_oO_OO0O.o..Tag is oOO_O)
					{
						str = ((oOO_O)this.o0O_oO_OO0O.o..Tag).o00o0_O_.____.();
					}
					else
					{
						str = ((IMBuddy)this.o0O_oO_OO0O.o..Tag).Name;
					}
					foreach (DataRow row in this.o0O_oO_OO0O.o..oo.O__..Select("[Name] = '" + str + "'", "Time"))
					{
						oo.O__..Rows.Remove(row);
					}
					this.oO0o0o.O_0o.().Pages[0].Links.Remove(this.o0O_oO_OO0O.o.);
					this.o0O_oO_OO0O.o. = null;
					this.Oo_.oOoo00_.().Rows.Count = 0;
					this.oO0o0o.O_0o.().Rows.Count = 0;
					if (this.oO0o0o.O_0o.().Pages[0].Links.Count == 0)
					{
						this.oO0o0o.O_0o.().Pages[0].PageVisible = false;
						this.OOO0OO0.O.().Enabled = false;
						this.OOo_0oo__0.O_O.().Enabled = false;
						this.oo._OOOOO_oo__.().Enabled = false;
						this.oo0O.oOoO00__O.().Enabled = false;
						this.o_.OO_o__0O.().Enabled = false;
						this.OOO00____oo.O.().Enabled = false;
						this.OoO0OO0.o0Oo_O.().Enabled = false;
						this.OOO00____oo.O.().Value = "";
						return;
					}
					num = Math.Min(num, this.oO0o0o.O_0o.().Pages[0].Links.Count - 1);
					this.o0O_oO_OO0O.o. = this.oO0o0o.O_0o.().Pages[0].Links[num];
					this.o0O_oO_OO0O.o..Text = ((IMBuddy)this.o0O_oO_OO0O.o..Tag).SimpleName + "←";
					this.Oo_.oOoo00_.().O0oo_.O_0.(default(DateTime));
					this.oO0o0o.O_0o.().O0oo_.O_0.(default(DateTime));
					this.o0o0o.00.();
					this.OOo_0o0._o0Oo. = true;
				}
			}
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x0008ED44 File Offset: 0x0008CF44
		private void <<EMPTY_NAME>>(int A_0, bool A_1, bool A_2 = false)
		{
			try
			{
				if (this.ooOOO_O__O._.().Parent == this.oO0o0o.O_0o.())
				{
					this.ooOOO_O__O._.().Visible = false;
					this.ooOOO_O__O._.().Parent.Controls.Remove(this.ooOOO_O__O._.());
				}
				if (this.O0._0O0__O.().Parent == this.oO0o0o.O_0o.())
				{
					this.O0._0O0__O.().Visible = false;
					this.O0._0O0__O.().Parent.Controls.Remove(this.O0._0O0__O.());
				}
				if (this.o0O_oO_OO0O.o. != null)
				{
					this.oO0o0o.O_0o.().O0oo_.O_0..Clear();
					this.oO0o0o.O_0o.().Ooo.0..Clear();
					this.oO0o0o.O_0o.().O0oo_.O_0..Clear();
					this.oO0o0o.O_0o.().ooOOoO.OO0O0..Clear();
					this.oO0o0o.O_0o.().oO0.o0..Clear();
					string text;
					if (this.o0O_oO_OO0O.o..Tag is OOO_0)
					{
						text = ((OOO_0)this.o0O_oO_OO0O.o..Tag).o0.o_O_Oo_00o_.();
					}
					else if (this.o0O_oO_OO0O.o..Tag is oOO_O)
					{
						text = ((oOO_O)this.o0O_oO_OO0O.o..Tag).o00o0_O_.____.();
					}
					else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
					{
						text = ((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).o0_O._o_0_0O0.();
					}
					else
					{
						text = ((IMBuddy)this.o0O_oO_OO0O.o..Tag).Name;
					}
					if (this.oO0o0o.O_0o.().Tag == null)
					{
						this.oO0o0o.O_0o.().Tag = new Dictionary<int, int>();
					}
					((Dictionary<int, int>)this.oO0o0o.O_0o.().Tag).Clear();
					string text2 = "";
					if (this.O0._0O0__O.().Checked)
					{
						text2 = "";
					}
					else if (this.o._o0O_oO.().Checked)
					{
						text2 = "[Content] Like '\u0002=(%)=' Or [Content] Like '\u0002=?%?='";
					}
					else if (this.ooOOO_O__O._.().Checked)
					{
						text2 = "[Content] Like '\u0002|%|\u0002' Or [Content] Like '\u0002<?%?>'";
					}
					if (Operators.CompareString(text2, "", true) == 0)
					{
						this.o0O_oO_OO0O.o..LoadFilter = "[Name] = '" + text + "'";
					}
					else
					{
						this.o0O_oO_OO0O.o..LoadFilter = string.Concat(new string[]
						{
							"[Name] = '",
							text,
							"' And (",
							text2,
							")"
						});
					}
					this.o0O_oO_OO0O.o..LoadTop = "30";
					int num = (int)Math.Round(this.o0O_oO_OO0O.o..TotalPages);
					if (A_0 == -1)
					{
						A_0 = num - 1;
					}
					ShareLibriay.LockWindowUpdate(base.Handle);
					if ((A_0 >= 0 && A_0 < num) || A_2)
					{
						this.oO0o0o.O_0o.().Rows.Count = 0;
						if (A_0 == 0)
						{
							if (this.o0O_oO_OO0O.o..Tag is OOO_0)
							{
								OOO_0 ooo_ = (OOO_0)this.o0O_oO_OO0O.o..Tag;
								this.O__o0o.__.(this.oO0o0o.O_0o.(), ooo_.oo__o0_O0.o00.(), this.o0O_oO_OO0O.o..UserName, ooo_.o0_OO0__.oooO_.(), ooo_.O_O0o0._0.(), ooo_.oo.___.());
							}
							else if (this.o0O_oO_OO0O.o..Tag is oOO_O)
							{
								oOO_O oOO_O = (oOO_O)this.o0O_oO_OO0O.o..Tag;
								this.O__o0o.__.(this.oO0o0o.O_0o.(), oOO_O.O._0oOOoooOoO.(), oOO_O.o0_o.00o__O.().Name, oOO_O.o0_o.00o__O.(), oOO_O.O___o.O0Ooo_0O.(), oOO_O.o0_o.00o__O.());
							}
							else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
							{
								o000_oo00o0O o000_oo00o0O = (o000_oo00o0O)this.o0O_oO_OO0O.o..Tag;
								this.O__o0o.__.(this.oO0o0o.O_0o.(), o000_oo00o0O.OOO.0___oO.(), o000_oo00o0O.oO0O0o__.O0__.(), o000_oo00o0O.O0.o00ooO000O.(), o000_oo00o0O.O_O._oo0O.(), o000_oo00o0O.oO0O0o__.O0__.());
							}
						}
						this.o0O_oO_OO0O.o..LoadPage = A_0;
						this.o0O_oO_OO0O.o..O0._O0OoO0____.(true, null);
						this.O_.o_.().Value = Conversions.ToString(A_0 + 1) + "/" + Conversions.ToString(num);
						if (this.o0O_oO_OO0O.o..DataRows.Count > 0)
						{
							o0oOooOO00o0 o0oOooOO00o = this.oO0o0o.O_0o.();
							o0oOooOO00o.BeginUpdate();
							foreach (DataRow dataRow in this.O0oOO0.Oo_..Select("", "Time"))
							{
								this.O__o0o.__.(o0oOooOO00o, dataRow);
								if (Operators.CompareString(dataRow["Read"].ToString(), "0", true) == 0)
								{
									dataRow["Read"] = 1;
								}
							}
							o0oOooOO00o.EndUpdate();
							if (o0oOooOO00o.Rows.Count > 0)
							{
								if (!A_1)
								{
									o0oOooOO00o.ShowCell(o0oOooOO00o.Rows.Count - 1, 0);
								}
								else
								{
									o0oOooOO00o.ShowCell(0, 0);
								}
							}
							o0oOooOO00o.Row = -1;
							if (this.O0oOO0.Oo_..GetChanges() != null)
							{
								this.o0O_oO_OO0O.o..oo.O__..Update(this.O0oOO0.Oo_.);
							}
						}
					}
					ShareLibriay.LockWindowUpdate(IntPtr.Zero);
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x0008F264 File Offset: 0x0008D464
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OOo_0o0._o0Oo.)
			{
				this.OOo_0o0._o0Oo. = false;
				this.O__o0o.__.(-1, false, false);
			}
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x0008F27E File Offset: 0x0008D47E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0O_oO_OO0O.o..DataRows.Count > 0 && this.o0O_oO_OO0O.o..LoadPage > 0)
			{
				this.O__o0o.__.(0, false, false);
			}
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x0008F2AA File Offset: 0x0008D4AA
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0O_oO_OO0O.o..DataRows.Count > 0 && this.o0O_oO_OO0O.o..LoadPage > 0)
			{
				this.O__o0o.__.(this.o0O_oO_OO0O.o..LoadPage - 1, false, false);
			}
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x0008F2E4 File Offset: 0x0008D4E4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0O_oO_OO0O.o..DataRows.Count > 0 && (double)this.o0O_oO_OO0O.o..LoadPage < this.o0O_oO_OO0O.o..TotalPages - 1.0)
			{
				this.O__o0o.__.(this.o0O_oO_OO0O.o..LoadPage + 1, true, false);
			}
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x0008F33C File Offset: 0x0008D53C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num = (int)Math.Round(this.o0O_oO_OO0O.o..TotalPages);
			if (this.o0O_oO_OO0O.o..DataRows.Count > 0 && this.o0O_oO_OO0O.o..LoadPage < num - 1)
			{
				this.O__o0o.__.(num - 1, true, false);
			}
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x0008F38C File Offset: 0x0008D58C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3000\u3000_\u3000 o_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u3002_u3000_u3000__u = new o\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3000\u3000_\u3000(this.o0O_oO_OO0O.o., this.o0_O000O0.OO00.());
			if (o_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u3002_u3000_u3000__u.ShowDialog() == DialogResult.OK)
			{
				Application.DoEvents();
				string text = o00O_O.oo0.0o0_0.(10);
				OOO_0 ooo_ = new OOO_0(o0000O___0.OO0_.0_.(o_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u3002_u3000_u3000__u.oOo0_0oo__o.0.().Text).Replace("\f", ""), this.o0O_oO_OO0O.o..O0o0__0__OO._., text, o0000O___0.OO0_.0_.(o_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u3002_u3000_u3000__u.OOO0._o.().Text));
				ooo_.oo.___.(o_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u3002_u3000_u3000__u.o_0OOOo.O0000_.);
				string text2 = this.o0O_oO_OO0O.o..UserName;
				try
				{
					foreach (IMBuddy imbuddy in o_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u3002_u3000_u3000__u.o_0OOOo.O0000_.)
					{
						text2 = text2 + "," + imbuddy.Name;
					}
				}
				finally
				{
					List<IMBuddy>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				text2 = text2.Trim(new char[]
				{
					','
				});
				ooo_.oo.___.(text2);
				string text3 = "\v";
				string s = string.Concat(new string[]
				{
					"*",
					text3,
					this.o0O_oO_OO0O.o..UserName,
					text3,
					this.o0O_oO_OO0O.o..o_o_0_oO0_.0oo.,
					text3,
					ooo_.oo__o0_O0.o00.(),
					text3,
					o_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u3002_u3000_u3000__u.OOO0._o.().Text.Trim(),
					text3,
					ooo_.o0.o_O_Oo_00o_.(),
					text3,
					text2
				});
				byte[] bytes = Encoding.Unicode.GetBytes(s);
				this.o0O_oO_OO0O.o..Oo0_o00o.o..Send(bytes, bytes.Length, this.o0O_oO_OO0O.o..O0o0__0__OO._.);
				DateTime now = DateTime.Now;
				bool flag;
				while (DateTime.Compare(DateTime.Now, now.AddSeconds(5.0)) < 0)
				{
					if (this.o0O_oO_OO0O.o..Oo0_o00o.o..Available > 0)
					{
						double totalSeconds = (DateTime.Now - now).TotalSeconds;
						IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
						byte[] bytes2 = this.o0O_oO_OO0O.o..Oo0_o00o.o..Receive(ref ipendPoint);
						if (Operators.CompareString(Encoding.Unicode.GetString(bytes2), "{OK}", true) == 0)
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					DataRow dataRow = this.o0O_oO_OO0O.o..o.0_0O..NewRow();
					dataRow["MeetingKey"] = ooo_.o0.o_O_Oo_00o_.();
					dataRow["Hostess"] = this.o0O_oO_OO0O.o..UserName;
					dataRow["MeetingName"] = ooo_.oo__o0_O0.o00.();
					dataRow["DateTime"] = ooo_.oo.___.();
					dataRow["Description"] = ooo_.o0_OO0__.oooO_.();
					dataRow["Members"] = ooo_.O_O0o0._0.();
					dataRow["Finish"] = false;
					this.o0O_oO_OO0O.o..o.0_0O..Rows.Add(dataRow);
					this.o0O_oO_OO0O.o..o.0_0O..Update(new DataRow[]
					{
						dataRow
					});
					C1TopicLink c1TopicLink = new C1TopicLink();
					c1TopicLink.Tag = ooo_;
					c1TopicLink.Text = ooo_.oo__o0_O0.o00.();
					c1TopicLink.ImageIndex = 9;
					this.oO0o0o.O_0o.().Pages[0].Links.Add(c1TopicLink);
					if (this.o0O_oO_OO0O.o. != null)
					{
						if (this.o0O_oO_OO0O.o..Tag is IMBuddy)
						{
							this.o0O_oO_OO0O.o..Text = ((IMBuddy)this.o0O_oO_OO0O.o..Tag).SimpleName;
						}
						else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
						{
							this.o0O_oO_OO0O.o..Text = ((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).OOO.0___oO.();
						}
					}
					this.Oo_.oOoo00_.().Rows.Count = 0;
					this.oO0o0o.O_0o.().Rows.Count = 0;
					this.Oo_.oOoo00_.().O0oo_.O_0.(default(DateTime));
					this.oO0o0o.O_0o.().O0oo_.O_0.(default(DateTime));
					this.o0O_oO_OO0O.o. = c1TopicLink;
					c1TopicLink.Text += "←";
					if (!this.oO0o0o.O_0o.().Pages[0].PageVisible)
					{
						this.oO0o0o.O_0o.().Pages[0].PageVisible = true;
					}
					this.o0O_oO_OO0O.o..oOo_o____o.o..Add(text, ooo_);
					this.O__o0o.__.(this.Oo_.oOoo00_.(), ooo_.oo__o0_O0.o00.(), this.o0O_oO_OO0O.o..UserName, ooo_.o0_OO0__.oooO_.(), text2, DateTime.Now);
					if (!this.oo0O.oOoO00__O.().Enabled)
					{
						this.OOO0OO0.O.().Enabled = true;
						this.OOo_0oo__0.O_O.().Enabled = true;
						this.oo._OOOOO_oo__.().Enabled = true;
						this.oo0O.oOoO00__O.().Enabled = true;
						this.o_.OO_o__0O.().Enabled = true;
						this.OOO00____oo.O.().Enabled = true;
						this.OoO0OO0.o0Oo_O.().Enabled = true;
					}
					this.oOoO.0.(ooo_.oo__o0_O0.o00.(), ooo_.o0.o_O_Oo_00o_.(), this.o0O_oO_OO0O.o..UserName, ooo_.o0_OO0__.oooO_.(), ooo_.O_O0o0._0.(), ooo_.oo.___.(), 0);
					this.o0o0o.00.();
				}
			}
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x0008F8C4 File Offset: 0x0008DAC4
		private void <<EMPTY_NAME>>(o0oOooOO00o0 A_0, string A_1, string A_2, string A_3, string A_4, DateTime A_5)
		{
			A_0.BeginUpdate();
			A_0.Rows.Count = A_0.Rows.Count + 1;
			A_0[A_0.Rows.Count - 1, 1] = Strings.Format(A_5, "yyyy年M月d日");
			A_0.Rows[A_0.Rows.Count - 1].Style = A_0.Styles["Date"];
			A_0.Rows[A_0.Rows.Count - 1].UserData = "0";
			A_0.Rows.Count = A_0.Rows.Count + 1;
			A_0[A_0.Rows.Count - 1, 1] = "会议开始:";
			A_0.Rows[A_0.Rows.Count - 1].UserData = "1";
			A_0.Rows.Count = A_0.Rows.Count + 1;
			A_0[A_0.Rows.Count - 1, 1] = string.Concat(new string[]
			{
				"名称:",
				A_1,
				"\r\n主题:",
				A_3,
				"\r\n时间:",
				Strings.Format(A_5, "yyyy-MM-dd HH:mm"),
				"\r\n召集人:",
				A_2,
				"\r\n参与者:",
				A_4
			});
			A_0.Rows[A_0.Rows.Count - 1].UserData = "2";
			A_0.O0oo_.O_0.(A_5.Date);
			A_0.Rows[A_0.Rows.Count - 2].Style = A_0.Styles["ReceiveContent"];
			A_0.Rows[A_0.Rows.Count - 1].Style = A_0.Styles["ReceiveContent"];
			A_0.AutoSizeRow(A_0.Rows.Count - 2);
			A_0.AutoSizeRow(A_0.Rows.Count - 1);
			A_0.EndUpdate();
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x0008FAF4 File Offset: 0x0008DCF4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				OOO_0 ooo_ = null;
				if (this.o0O_oO_OO0O.o..Tag is OOO_0)
				{
					ooo_ = (OOO_0)this.o0O_oO_OO0O.o..Tag;
				}
				else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
				{
					o000_oo00o0O o000_oo00o0O = (o000_oo00o0O)this.o0O_oO_OO0O.o..Tag;
					if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(o000_oo00o0O.o0_O._o_0_0O0.()))
					{
						ooo_ = this.o0O_oO_OO0O.o..oOo_o____o.o.[o000_oo00o0O.o0_O._o_0_0O0.()];
					}
				}
				if (ooo_ != null)
				{
					if (MessageBox.Show("确定要结束会议\"" + ooo_.oo__o0_O0.o00.() + "\"吗?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
					{
						char value = '\v';
						string a_ = string.Concat(new string[]
						{
							"*2",
							Conversions.ToString(value),
							this.o0O_oO_OO0O.o..UserName,
							Conversions.ToString(value),
							this.o0O_oO_OO0O.o..o_o_0_oO0_.0oo.,
							Conversions.ToString(value),
							ooo_.o0.o_O_Oo_00o_.()
						});
						this.o0O_oO_OO0O.o..O.oooO___OO.(a_);
						DataRow[] array = this.o0O_oO_OO0O.o..o.0_0O..Select("[MeetingKey] = '" + ooo_.o0.o_O_Oo_00o_.() + "'", "");
						checked
						{
							for (int i = 0; i < array.Length; i++)
							{
								array[i]["Finish"] = true;
							}
							new OleDbCommand("Update Meetings Set [Finish] = True Where [MeetingKey] = '" + ooo_.o0.o_O_Oo_00o_.() + "'", this.o0O_oO_OO0O.o..OoO.000O0o.).ExecuteNonQuery();
						}
						if (this.o0O_oO_OO0O.o. != null && this.o0O_oO_OO0O.o..Tag is OOO_0)
						{
							this.oo._OOOOO_oo__.().PerformClick();
							this.o0O_oO_OO0O.o..oOo_o____o.o..Remove(ooo_.o0.o_O_Oo_00o_.());
							if (this.Oo_.oOoo00_.().Pages.Count > 0)
							{
								int num = this.Oo_.oOoo00_.().Pages.Count - 1;
								for (int j = 0; j <= num; j++)
								{
									C1TopicPage c1TopicPage = this.Oo_.oOoo00_.().Pages[j];
									try
									{
										foreach (object obj in c1TopicPage.Links)
										{
											C1TopicLink c1TopicLink = (C1TopicLink)obj;
											if (Operators.CompareString(((o000_oo00o0O)c1TopicLink.Tag).o0_O._o_0_0O0.(), ooo_.o0.o_O_Oo_00o_.(), true) == 0)
											{
												c1TopicLink.ImageIndex = 13;
												((o000_oo00o0O)c1TopicLink.Tag).oO.__o0_00.(true);
												if (this.o0O_oO_OO0O.o. == null || this.o0O_oO_OO0O.o. == c1TopicLink)
												{
													this.OOO0OO0.O.().Enabled = false;
													this.OOo_0oo__0.O_O.().Enabled = false;
													this.oo._OOOOO_oo__.().Enabled = false;
													this.oo0O.oOoO00__O.().Enabled = false;
													this.o_.OO_o__0O.().Enabled = false;
													this.OOO00____oo.O.().Enabled = false;
													this.OoO0OO0.o0Oo_O.().Enabled = false;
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
							}
						}
					}
				}
			}
			catch (Exception a_2)
			{
				O0_0_O__.o0OOo__._o.(a_2, "");
			}
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x0008FE60 File Offset: 0x0008E060
		internal void <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3, string A_4, DateTime A_5, int A_6 = -1)
		{
			bool flag = true;
			string text = Strings.Format(A_5, "yyyy年MM月");
			if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(A_1) || this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(A_1))
			{
				flag = false;
			}
			if (this.Oo_.oOoo00_.().FindPage(text) == null)
			{
				C1TopicPage c1TopicPage = new C1TopicPage();
				c1TopicPage.Text = text;
				this.Oo_.oOoo00_.().Pages.Add(c1TopicPage);
				c1TopicPage.ImageList = this.o0_O000O0.OO00.();
			}
			o000_oo00o0O tag = new o000_oo00o0O(A_0, A_1, A_2, A_3, A_4, flag);
			C1TopicLink c1TopicLink = new C1TopicLink();
			c1TopicLink.Tag = tag;
			c1TopicLink.Text = A_0;
			if (flag)
			{
				c1TopicLink.ImageIndex = 13;
			}
			else
			{
				c1TopicLink.ImageIndex = 9;
			}
			C1TopicPage c1TopicPage2 = this.Oo_.oOoo00_.().FindPage(text);
			if (A_6 == -1)
			{
				c1TopicPage2.Links.Add(c1TopicLink);
			}
			else
			{
				c1TopicPage2.Links.Insert(0, c1TopicLink);
			}
			if (!this.oO0o0o.O_0o.().TabPages[1].TabVisible)
			{
				this.oO0o0o.O_0o.().TabPages[1].TabVisible = true;
			}
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x0008FF80 File Offset: 0x0008E180
		private void <<EMPTY_NAME>>(object A_0, C1TopicBarClickEventArgs A_1)
		{
			if (this.o0O_oO_OO0O.o. != A_1.Link)
			{
				if (this.o0O_oO_OO0O.o. != null)
				{
					if (this.o0O_oO_OO0O.o..Tag is IMBuddy)
					{
						this.o0O_oO_OO0O.o..Text = ((IMBuddy)this.o0O_oO_OO0O.o..Tag).SimpleName;
					}
					else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
					{
						this.o0O_oO_OO0O.o..Text = ((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).OOO.0___oO.();
					}
				}
				A_1.Link.Text = ((o000_oo00o0O)A_1.Link.Tag).OOO.0___oO.() + "←";
				string text = ((o000_oo00o0O)A_1.Link.Tag).o0_O._o_0_0O0.();
				if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(text))
				{
					C1TopicLink c1TopicLink = this.oO0o0o.O_0o.().Pages[0].FindLinkByTag(this.o0O_oO_OO0O.o..oOo_o____o.o.[text]);
					if (c1TopicLink != null)
					{
						c1TopicLink.Text = this.o0O_oO_OO0O.o..oOo_o____o.o.[text].oo__o0_O0.o00.();
					}
				}
				if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(text))
				{
					C1TopicLink c1TopicLink2 = this.oO0o0o.O_0o.().Pages[0].FindLinkByTag(this.o0O_oO_OO0O.o..oOo_o____o.o.[text]);
					if (c1TopicLink2 != null)
					{
						c1TopicLink2.Text = this.o0O_oO_OO0O.o..oOo_o____o.o.[text].O._0oOOoooOoO.();
					}
				}
				if (this.o0O_oO_OO0O.o. != null && this.o0O_oO_OO0O.o..Tag is OOO_0 && Operators.CompareString(((OOO_0)this.o0O_oO_OO0O.o..Tag).o0.o_O_Oo_00o_.(), text, true) == 0)
				{
					this.o0O_oO_OO0O.o. = A_1.Link;
					return;
				}
				if (this.o0O_oO_OO0O.o. != null && this.o0O_oO_OO0O.o..Tag is oOO_O && Operators.CompareString(((oOO_O)this.o0O_oO_OO0O.o..Tag).o00o0_O_.____.(), text, true) == 0)
				{
					this.o0O_oO_OO0O.o. = A_1.Link;
					return;
				}
				bool flag;
				if (this.o0O_oO_OO0O.o. == null)
				{
					flag = true;
				}
				else if (this.o0O_oO_OO0O.o..Tag != A_1.Link.Tag)
				{
					flag = true;
				}
				this.o0O_oO_OO0O.o. = A_1.Link;
				if (flag)
				{
					this.Oo_.oOoo00_.().Rows.Count = 0;
					this.oO0o0o.O_0o.().Rows.Count = 0;
					this.Oo_.oOoo00_.().O0oo_.O_0.(default(DateTime));
					this.oO0o0o.O_0o.().O0oo_.O_0.(default(DateTime));
					this.OOo_0o0._o0Oo. = false;
					this.o0o0o.00.();
					this.O__o0o.__.(-1, false, false);
				}
				bool flag2 = !((o000_oo00o0O)A_1.Link.Tag).oO0O0o__.O0__.();
				this.OOO0OO0.O.().Enabled = flag2;
				this.OOo_0oo__0.O_O.().Enabled = flag2;
				this.oo._OOOOO_oo__.().Enabled = flag2;
				this.oo0O.oOoO00__O.().Enabled = flag2;
				this.o_.OO_o__0O.().Enabled = true;
				this.OOO00____oo.O.().Enabled = flag2;
				this.OoO0OO0.o0Oo_O.().Enabled = flag2;
				if (!flag2)
				{
					this.Oo_.oOoo00_.().SelectedIndex = 1;
				}
			}
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x000902A0 File Offset: 0x0008E4A0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0O_oO_OO0O.o. != null)
			{
				FormWindowState windowState = OO_00oOO.BaseMainForm.WindowState;
				bool flag;
				if (Control.ModifierKeys == Keys.Control)
				{
					flag = true;
				}
				if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
				{
					if (((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).oO0O0o__.O0__.())
					{
						return;
					}
					this.o_.oO00O.();
				}
				else
				{
					this.oooo_o._000o_.();
				}
				if (Operators.CompareString(((IMBuddy)this.o0O_oO_OO0O.o..Tag).Name, "[System]", true) != 0)
				{
					if (((IMBuddy)this.o0O_oO_OO0O.o..Tag).OoO_o__oOOo.o. == 0 || ((IMBuddy)this.o0O_oO_OO0O.o..Tag).ooOOo__.OO. == 0 || this.o0O_oO_OO0O.o..ThroughServer)
					{
						flag = true;
					}
					if (this.O_o_oOO0.0.().Checked)
					{
						base.WindowState = FormWindowState.Minimized;
						base.Hide();
						Application.DoEvents();
					}
					else if (this.o__oOoo.0.().Checked)
					{
						base.WindowState = FormWindowState.Minimized;
						OO_00oOO.BaseMainForm.WindowState = FormWindowState.Minimized;
						OO_00oOO.BaseMainForm.Hide();
						Application.DoEvents();
					}
					try
					{
						string text = O00O0_oo_.Ooo_Oo.O0ooO.() + "capture.exe";
						if (OO_00oOO.FileSys.FileExists(text))
						{
							Image image = Clipboard.GetImage();
							if (image != null)
							{
								Clipboard.Clear();
							}
							Process process = new Process();
							process.File = text;
							process.Start();
							process.WaitForExit();
							Image image2 = Clipboard.GetImage();
							if (image2 == null)
							{
								if (image != null)
								{
									Clipboard.SetImage(image);
								}
							}
							else
							{
								string tempFileName = Path.GetTempFileName();
								string tempFileName2 = Path.GetTempFileName();
								image2.Save(tempFileName, ImageFormat.Png);
								image2.Save(tempFileName2, ImageFormat.Jpeg);
								FileInfo fileInfo = new FileInfo(tempFileName);
								FileInfo fileInfo2 = new FileInfo(tempFileName2);
								string text2;
								if (fileInfo.Length < fileInfo2.Length)
								{
									text2 = ".png";
									OO_00oOO.FileSys.DeleteFile(tempFileName2);
								}
								else
								{
									text2 = ".jpg";
									OO_00oOO.FileSys.DeleteFile(tempFileName);
								}
								string text3 = string.Concat(new string[]
								{
									OO_00oOO.ProjectPath,
									"QQClient\\CaptureFiles\\",
									Strings.Format(DateTime.Today, "yyyyMM"),
									"\\",
									o00O_O.oo0.0o0_0.(10),
									text2
								});
								string parentPath = OO_00oOO.FileSys.GetParentPath(text3);
								if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
								{
									OO_00oOO.FileSys.CreateDirectory(parentPath);
								}
								if (Operators.CompareString(text2, ".png", true) == 0)
								{
									OO_00oOO.FileSys.MoveFile(tempFileName, text3);
								}
								else
								{
									OO_00oOO.FileSys.MoveFile(tempFileName2, text3);
								}
								this.O0_0._o0Oo.(text3.Substring((OO_00oOO.ProjectPath + "QQClient\\CaptureFiles\\").Length));
								if (this.o0O_oO_OO0O.o..Tag is IMBuddy)
								{
									IMBuddy imbuddy = (IMBuddy)this.o0O_oO_OO0O.o..Tag;
									object[] parameter = new object[]
									{
										imbuddy,
										text3,
										SendTypeEnum.Capture,
										null,
										flag
									};
									new Thread(new ParameterizedThreadStart(this.o0O_oO_OO0O.o..oOoo0O0.O0.)).Start(parameter);
								}
							}
						}
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
					}
					finally
					{
						if (!OO_00oOO.BaseMainForm.Visible)
						{
							OO_00oOO.BaseMainForm.Show();
						}
						if (!base.Visible)
						{
							base.Show(OO_00oOO.BaseMainForm);
						}
						if (OO_00oOO.BaseMainForm.WindowState == FormWindowState.Minimized)
						{
							OO_00oOO.BaseMainForm.WindowState = windowState;
						}
						if (base.WindowState == FormWindowState.Minimized)
						{
							base.WindowState = FormWindowState.Normal;
						}
					}
				}
			}
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x00090660 File Offset: 0x0008E860
		internal void <<EMPTY_NAME>>(string A_0)
		{
			try
			{
				if (this.o0O_oO_OO0O.o. != null)
				{
					if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
					{
						if (((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).oO0O0o__.O0__.())
						{
							return;
						}
						this.o_.oO00O.();
					}
					else
					{
						this.oooo_o._000o_.();
					}
					if (Operators.CompareString(A_0, "", true) != 0)
					{
						string a_ = "\u0002=(" + A_0 + ")=";
						string a_2 = null;
						string a_3;
						if (this.o0O_oO_OO0O.o..Tag is OOO_0)
						{
							a_3 = ((OOO_0)this.o0O_oO_OO0O.o..Tag).o0.o_O_Oo_00o_.();
							a_2 = this.o0O_oO_OO0O.o..UserName;
						}
						else if (this.o0O_oO_OO0O.o..Tag is oOO_O)
						{
							a_3 = ((oOO_O)this.o0O_oO_OO0O.o..Tag).o00o0_O_.____.();
							a_2 = this.o0O_oO_OO0O.o..UserName;
						}
						else
						{
							if (!(this.o0O_oO_OO0O.o..Tag is IMBuddy))
							{
								return;
							}
							a_3 = ((IMBuddy)this.o0O_oO_OO0O.o..Tag).Name;
						}
						this.o0O_oO_OO0O.o..O.oooO___OO.(a_3, a_, 2, 1, a_2);
					}
				}
			}
			catch (Exception a_4)
			{
				O0_0_O__.o0OOo__._o.(a_4, "");
			}
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x000907C0 File Offset: 0x0008E9C0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			foreach (C1FlexGrid c1FlexGrid in new C1FlexGrid[]
			{
				this.Oo_.oOoo00_.(),
				this.oO0o0o.O_0o.()
			})
			{
				if (c1FlexGrid.Tag == null)
				{
					break;
				}
				Dictionary<int, int> dictionary = (Dictionary<int, int>)c1FlexGrid.Tag;
				try
				{
					foreach (int row in dictionary.Values)
					{
						string text = c1FlexGrid[row, 1].ToString();
						int num;
						if (text.IndexOf(".") < 0)
						{
							num = 1;
						}
						else
						{
							num = text.Length - text.IndexOf(".");
							if (num == 6)
							{
								num = 1;
							}
							else
							{
								num++;
							}
						}
						c1FlexGrid[row, 1] = "正在加载 " + ".".PadRight(num, '.');
					}
				}
				finally
				{
					Dictionary<int, int>.ValueCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x000908C4 File Offset: 0x0008EAC4
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.O && (Control.ModifierKeys & Keys.Control) == Keys.Control && (Control.ModifierKeys & Keys.Shift) == Keys.Shift)
			{
				this.OoO0OO0.o0Oo_O.().PerformClick();
			}
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x000908FF File Offset: 0x0008EAFF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O__0ooo.o. = true;
			Application.Idle += this.o_.0O.;
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x0009091C File Offset: 0x0008EB1C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0O_oO_OO0O.o..AllowSendFile)
			{
				try
				{
					if (this.o0O_oO_OO0O.o. != null)
					{
						if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
						{
							if (((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).oO0O0o__.O0__.())
							{
								return;
							}
							this.o_.oO00O.();
						}
						else
						{
							this.oooo_o._000o_.();
						}
						IMBuddy imbuddy = (IMBuddy)this.o0O_oO_OO0O.o..Tag;
						if (Operators.CompareString(imbuddy.Name, "[System]", true) != 0)
						{
							bool flag;
							if (Control.ModifierKeys == Keys.Control)
							{
								flag = true;
							}
							OpenFileDialog openFileDialog = new OpenFileDialog();
							openFileDialog.Multiselect = true;
							if (openFileDialog.ShowDialog() == DialogResult.OK)
							{
								if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
								{
									if (((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).oO0O0o__.O0__.())
									{
										return;
									}
									this.o_.oO00O.();
								}
								else
								{
									this.oooo_o._000o_.();
								}
								string text = "\v";
								foreach (string text2 in openFileDialog.FileNames)
								{
									O_o o_o = new O_o(this.o0O_oO_OO0O.o., imbuddy, text2, SendTypeEnum.ManualFile);
									o_o.o.o0O_00oOO__.().Text = OO_00oOO.FileSys.GetName(text2);
									FileInfo fileInfo = new FileInfo(text2);
									string text3;
									if (fileInfo.Length / 1024L < 1000L)
									{
										text3 = (fileInfo.Length / 1024L).ToString() + "K";
									}
									else
									{
										text3 = Strings.Format((double)fileInfo.Length / 1024.0 / 1024.0, "0.00") + "M";
									}
									o_o.o000_ooO__.o.().Text = text3;
									if (this.o0O_oO_OO0O.o..oOo_o____o.o. == null)
									{
										this.o0O_oO_OO0O.o..oOo_o____o.o. = new O\u3002\u3002\u3002(this.o0O_oO_OO0O.o.);
										this.o0O_oO_OO0O.o..oOo_o____o.o..Owner = OO_00oOO.BaseMainForm;
									}
									this.o0O_oO_OO0O.o..oOo_o____o.o..ooO.0O.(o_o);
									this.o0O_oO_OO0O.o..oOo_o____o.o..Show();
									if (((IMBuddy)this.o0O_oO_OO0O.o..Tag).OoO_o__oOOo.o. == 0 || ((IMBuddy)this.o0O_oO_OO0O.o..Tag).ooOOo__.OO. == 0 || flag)
									{
										object[] parameter = new object[]
										{
											imbuddy,
											text2,
											SendTypeEnum.ManualFile,
											o_o,
											flag
										};
										o_o.oo_o0__.o_.().Visible = false;
										new Thread(new ParameterizedThreadStart(this.o0O_oO_OO0O.o..oOoo0O0.O0.)).Start(parameter);
										if (imbuddy is OOO_0 || imbuddy is oOO_O)
										{
											string a_ = string.Concat(new string[]
											{
												"\u0002(我方开始上传文件\"",
												OO_00oOO.FileSys.GetName(text2),
												"\"(",
												text3,
												"))\u0002"
											});
											this.o0O_oO_OO0O.o..O.oooO___OO.(o0000O___0.OO0_.0_.(imbuddy), a_, 2, 1, this.o0O_oO_OO0O.o..UserName);
										}
										else
										{
											string a_ = string.Concat(new string[]
											{
												"\u0002(我方开始离线发送文件\"",
												OO_00oOO.FileSys.GetName(text2),
												"\"(",
												text3,
												"))\u0002"
											});
											this.o0O_oO_OO0O.o..O.oooO___OO.(o0000O___0.OO0_.0_.(imbuddy), a_, 2, 1, null);
										}
									}
									else
									{
										string a_2 = string.Concat(new string[]
										{
											"%5",
											text,
											this.o0O_oO_OO0O.o..UserName,
											text,
											this.o0O_oO_OO0O.o..o_o_0_oO0_.0oo.,
											text,
											o_o.o0.O__oO_.,
											text,
											OO_00oOO.FileSys.GetName(text2),
											text,
											text3
										});
										this.o0O_oO_OO0O.o..O.oooO___OO.(imbuddy.Name, a_2);
										a_2 = string.Concat(new string[]
										{
											"\u0002(我方请求发送文件\"",
											OO_00oOO.FileSys.GetName(text2),
											"\"(",
											text3,
											"))\u0002"
										});
										this.o0O_oO_OO0O.o..O.oooO___OO.(imbuddy.Name, a_2, 2, 1, null);
									}
								}
							}
						}
					}
				}
				catch (Exception a_3)
				{
					O0_0_O__.o0OOo__._o.(a_3, "");
				}
			}
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x00090D9C File Offset: 0x0008EF9C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OOO_0 ooo_ = null;
			if (this.o0O_oO_OO0O.o..Tag is OOO_0)
			{
				ooo_ = (OOO_0)this.o0O_oO_OO0O.o..Tag;
			}
			else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
			{
				o000_oo00o0O o000_oo00o0O = (o000_oo00o0O)this.o0O_oO_OO0O.o..Tag;
				if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(o000_oo00o0O.o0_O._o_0_0O0.()))
				{
					ooo_ = this.o0O_oO_OO0O.o..oOo_o____o.o.[o000_oo00o0O.o0_O._o_0_0O0.()];
				}
			}
			if (ooo_ != null)
			{
				o\u3000\u3000\u3002\u3002\u30000\u3000\u3002_\u3002\u3002\u3002 o_u3000_u3000_u3002_u3002_u30000_u3000_u3002__u3002_u3002_u = new o\u3000\u3000\u3002\u3002\u30000\u3000\u3002_\u3002\u3002\u3002(this.o0O_oO_OO0O.o., this.o0_O000O0.OO00.(), ooo_.o0_OO0__.oooO_.());
				if (o_u3000_u3000_u3002_u3002_u30000_u3000_u3002__u3002_u3002_u.ShowDialog() == DialogResult.OK)
				{
					string text = "\v";
					string text2 = "";
					string text3 = "";
					string text4 = string.Concat(new string[]
					{
						"*2",
						text,
						this.o0O_oO_OO0O.o..UserName,
						text,
						this.o0O_oO_OO0O.o..o_o_0_oO0_.0oo.,
						text,
						ooo_.o0.o_O_Oo_00o_.()
					});
					try
					{
						foreach (IMBuddy imbuddy in ooo_.o0_OO0__.oooO_.())
						{
							if (!o_u3000_u3000_u3002_u3002_u30000_u3000_u3002__u3002_u3002_u.OO.o_Oo_..Contains(imbuddy))
							{
								text3 = text3 + "," + imbuddy.Name;
								if (imbuddy.OnLine)
								{
									this.o0O_oO_OO0O.o..O.oooO___OO.(imbuddy.Name, text4);
								}
							}
						}
					}
					finally
					{
						List<IMBuddy>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					string text5 = this.o0O_oO_OO0O.o..UserName;
					try
					{
						foreach (IMBuddy imbuddy2 in o_u3000_u3000_u3002_u3002_u30000_u3000_u3002__u3002_u3002_u.OO.o_Oo_.)
						{
							text5 = text5 + "," + imbuddy2.Name;
						}
					}
					finally
					{
						List<IMBuddy>.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
					text5 = text5.Trim(new char[]
					{
						','
					});
					text4 = string.Concat(new string[]
					{
						"*",
						text,
						this.o0O_oO_OO0O.o..UserName,
						text,
						ooo_.oo__o0_O0.o00.(),
						text,
						ooo_.o0_OO0__.oooO_.(),
						text,
						ooo_.o0.o_O_Oo_00o_.(),
						text,
						text5,
						text,
						Strings.Format(ooo_.oo.___.(), "MM/dd/yyyy HH:ss")
					});
					try
					{
						foreach (IMBuddy imbuddy3 in o_u3000_u3000_u3002_u3002_u30000_u3000_u3002__u3002_u3002_u.OO.o_Oo_.)
						{
							if (!ooo_.o0_OO0__.oooO_.().Contains(imbuddy3))
							{
								text2 = text2 + "," + imbuddy3.Name;
								if (imbuddy3.OnLine)
								{
									this.o0O_oO_OO0O.o..O.oooO___OO.(imbuddy3.Name, text4);
								}
							}
							else
							{
								this.o0O_oO_OO0O.o..Send(imbuddy3.Name, string.Concat(new string[]
								{
									text,
									this.o0O_oO_OO0O.o..UserName,
									text,
									ooo_.oo__o0_O0.o00.(),
									text,
									text5
								}), false, false);
							}
						}
					}
					finally
					{
						List<IMBuddy>.Enumerator enumerator3;
						((IDisposable)enumerator3).Dispose();
					}
					ooo_.oo.___.(o_u3000_u3000_u3002_u3002_u30000_u3000_u3002__u3002_u3002_u.OO.o_Oo_.);
					ooo_.oo.___.(text5);
					text4 = string.Concat(new string[]
					{
						"*3",
						text,
						this.o0O_oO_OO0O.o..UserName,
						text,
						this.o0O_oO_OO0O.o..o_o_0_oO0_.0oo.,
						text,
						ooo_.o0.o_O_Oo_00o_.(),
						text,
						text5
					});
					this.o0O_oO_OO0O.o..O.oooO___OO.(text4);
					text4 = string.Concat(new string[]
					{
						"*3",
						text,
						this.o0O_oO_OO0O.o..UserName,
						text,
						this.o0O_oO_OO0O.o..o_o_0_oO0_.0oo.,
						text,
						ooo_.o0.o_O_Oo_00o_.(),
						text,
						text2.Trim(new char[]
						{
							','
						}),
						text,
						text3.Trim(new char[]
						{
							','
						})
					});
					try
					{
						foreach (IMBuddy imbuddy4 in ooo_.o0_OO0__.oooO_.())
						{
							if (imbuddy4.OnLine)
							{
								this.o0O_oO_OO0O.o..O.oooO___OO.(imbuddy4.Name, text4);
							}
						}
					}
					finally
					{
						List<IMBuddy>.Enumerator enumerator4;
						((IDisposable)enumerator4).Dispose();
					}
					if (Operators.CompareString(text2.Trim(new char[]
					{
						','
					}), "", true) > 0)
					{
						text4 = "\u0002(有新用户加入会议:\r\n" + text2.Trim(new char[]
						{
							','
						}) + ")\u0002";
						this.o0O_oO_OO0O.o..O.oooO___OO.(ooo_.o0.o_O_Oo_00o_.(), text4, 2, 1, this.o0O_oO_OO0O.o..UserName);
					}
					if (Operators.CompareString(text3.Trim(new char[]
					{
						','
					}), "", true) > 0)
					{
						text4 = "\u0002(有用户被请出会议:\r\n" + text3.Trim(new char[]
						{
							','
						}) + ")\u0002";
						this.o0O_oO_OO0O.o..O.oooO___OO.(ooo_.o0.o_O_Oo_00o_.(), text4, 2, 1, this.o0O_oO_OO0O.o..UserName);
					}
				}
			}
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x000912F0 File Offset: 0x0008F4F0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0_O000O0.OO00.().BackColor = Color.FromArgb(241, 248, 254);
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x00091311 File Offset: 0x0008F511
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0_O000O0.OO00.().BackColor = Color.FromArgb(187, 206, 230);
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x00091334 File Offset: 0x0008F534
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			this.o_O_0.0.();
			bool visible;
			if (this.o0O_oO_OO0O.o. != null)
			{
				if (this.o0O_oO_OO0O.o..Tag is OOO_0)
				{
					visible = true;
				}
				else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
				{
					o000_oo00o0O o000_oo00o0O = (o000_oo00o0O)this.o0O_oO_OO0O.o..Tag;
					if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(o000_oo00o0O.o0_O._o_0_0O0.()))
					{
						visible = true;
					}
				}
			}
			this.OoO_0o._O.().Visible = visible;
			this.O0__o_0_o._.().Visible = visible;
			this.o__oOoo.0.().Visible = visible;
			this.O.0O_00O.().Show(this.o0_O000O0.OO00.(), 0, this.o0_O000O0.OO00.().Height);
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x000913E4 File Offset: 0x0008F5E4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o0oOooOO00o0 o0oOooOO00o = (o0oOooOO00o0)A_0;
			if (o0oOooOO00o.O0oo_.O_0..ContainsKey(o0oOooOO00o.RowSel) && OO_00oOO.FileSys.FileExists(o0oOooOO00o.O0oo_.O_0.[o0oOooOO00o.RowSel]))
			{
				Process.Start(o0oOooOO00o.O0oo_.O_0.[o0oOooOO00o.RowSel]);
			}
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x00091440 File Offset: 0x0008F640
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.Oooo.__00_O0O_.().ForeColor = this.Oo_.oOoo00_.().Styles.Highlight.ForeColor;
			this.o0_O.0_0OO_o_.().ForeColor = this.Oo_.oOoo00_.().Styles.Highlight.ForeColor;
			this.OO.00.().ForeColor = this.Oo_.oOoo00_.().Styles.Highlight.ForeColor;
			try
			{
				o0oOooOO00o0 o0oOooOO00o = (o0oOooOO00o0)A_0;
				if (o0oOooOO00o.Rows.Count != 0)
				{
					int bottomRow = o0oOooOO00o.Selection.BottomRow;
					if ((!this.ooOOO_O__O._.().Visible || this.ooOOO_O__O._.().Parent != A_0) && o0oOooOO00o.O0oo_.O_0..ContainsKey(bottomRow))
					{
						o0oOooOO00o.BeginUpdate();
						this.ooOOO_O__O._.().Visible = false;
						int x = o0oOooOO00o.Width - this.ooOOO_O__O._.().Width - Conversions.ToInteger(Interaction.IIf(o0oOooOO00o.ScrollBarsVisible == ScrollBars.Vertical, SystemInformation.VerticalScrollBarWidth, 0));
						int y = o0oOooOO00o.Rows[bottomRow].Bottom - this.ooOOO_O__O._.().Height + o0oOooOO00o.ScrollPosition.Y;
						this.ooOOO_O__O._.().Location = new Point(x, y);
						this.ooOOO_O__O._.().Tag = bottomRow;
						this.ooOOO_O__O._.().Anchor = AnchorStyles.Right;
						o0oOooOO00o.Controls.Add(this.ooOOO_O__O._.());
						this.ooOOO_O__O._.().Visible = true;
						o0oOooOO00o.EndUpdate();
					}
					if ((!this.o._o0O_oO.().Visible || this.o._o0O_oO.().Parent != A_0) && o0oOooOO00o.ooOOoO.OO0O0..ContainsKey(bottomRow))
					{
						o0oOooOO00o.BeginUpdate();
						this.o._o0O_oO.().Visible = false;
						int x2 = o0oOooOO00o.Width - this.o._o0O_oO.().Width - Conversions.ToInteger(Interaction.IIf(o0oOooOO00o.ScrollBarsVisible == ScrollBars.Vertical, SystemInformation.VerticalScrollBarWidth, 0));
						int y2 = o0oOooOO00o.Rows[bottomRow].Top - this.o._o0O_oO.().Height + o0oOooOO00o.ScrollPosition.Y - 5;
						this.o._o0O_oO.().Location = new Point(x2, y2);
						this.o._o0O_oO.().Tag = bottomRow;
						this.o._o0O_oO.().Anchor = AnchorStyles.Right;
						o0oOooOO00o.Controls.Add(this.o._o0O_oO.());
						this.o._o0O_oO.().Visible = true;
						o0oOooOO00o.EndUpdate();
					}
					if ((!this.O0._0O0__O.().Visible || this.O0._0O0__O.().Parent != A_0) && o0oOooOO00o.Ooo.0..ContainsKey(bottomRow))
					{
						o0oOooOO00o.BeginUpdate();
						this.O0._0O0__O.().Visible = false;
						int x3 = o0oOooOO00o.Width - this.O0._0O0__O.().Width - Conversions.ToInteger(Interaction.IIf(o0oOooOO00o.ScrollBarsVisible == ScrollBars.Vertical, SystemInformation.VerticalScrollBarWidth, 0));
						int y3 = o0oOooOO00o.Rows[bottomRow].Bottom - this.O0._0O0__O.().Height + o0oOooOO00o.ScrollPosition.Y;
						this.O0._0O0__O.().Location = new Point(x3, y3);
						this.O0._0O0__O.().Tag = bottomRow;
						this.O0._0O0__O.().Anchor = AnchorStyles.Right;
						o0oOooOO00o.Controls.Add(this.O0._0O0__O.());
						this.O0._0O0__O.().Visible = true;
						o0oOooOO00o.EndUpdate();
					}
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x00091804 File Offset: 0x0008FA04
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o0oOooOO00o0 o0oOooOO00o = (o0oOooOO00o0)this.ooOOO_O__O._.().Parent;
			int key = Conversions.ToInteger(this.ooOOO_O__O._.().Tag);
			if (o0oOooOO00o.O0oo_.O_0..ContainsKey(key))
			{
				string text = o0oOooOO00o.O0oo_.O_0.[key]["Content"].ToString();
				text = text.Substring(2, text.Length - 4);
				string[] array = text.Split(new char[]
				{
					'\t'
				});
				text = OO_00oOO.ProjectPath + "QQClient\\ReceivedFiles\\" + array[0];
				if (OO_00oOO.FileSys.FileExists(text))
				{
					new Process
					{
						StartInfo = 
						{
							FileName = text
						}
					}.Start();
				}
			}
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x000918B8 File Offset: 0x0008FAB8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o0oOooOO00o0 o0oOooOO00o = (o0oOooOO00o0)this.ooOOO_O__O._.().Parent;
			int key = Conversions.ToInteger(this.ooOOO_O__O._.().Tag);
			if (o0oOooOO00o.O0oo_.O_0..ContainsKey(key))
			{
				string text = o0oOooOO00o.O0oo_.O_0.[key]["Content"].ToString();
				text = text.Substring(2, text.Length - 4);
				string[] array = text.Split(new char[]
				{
					'\t'
				});
				text = OO_00oOO.ProjectPath + "QQClient\\ReceivedFiles\\" + array[0];
				if (OO_00oOO.FileSys.FileExists(text))
				{
					Process.Start("explorer.exe", "/select," + text);
				}
			}
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x0009196C File Offset: 0x0008FB6C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o0oOooOO00o0 o0oOooOO00o = (o0oOooOO00o0)this.O0._0O0__O.().Parent;
			int key = Conversions.ToInteger(this.O0._0O0__O.().Tag);
			try
			{
				if (o0oOooOO00o.Ooo.0..ContainsKey(key))
				{
					DataRow dataRow = o0oOooOO00o.Ooo.0.[key];
					int item = Conversions.ToInteger(dataRow["_Identify"]);
					object o.ooooO0oO. = this.o0O_oO_OO0O.o..O.ooooO0oO.;
					lock (o.ooooO0oO.)
					{
						if (!this.o0O_oO_OO0O.o..O.ooooO0oO..Contains(item))
						{
							string text = dataRow["Content"].ToString();
							if (text.StartsWith("http://", StringComparison.CurrentCultureIgnoreCase) || text.StartsWith("https://", StringComparison.CurrentCultureIgnoreCase) || text.EndsWith(".com", StringComparison.CurrentCultureIgnoreCase) || text.EndsWith(".cn", StringComparison.CurrentCultureIgnoreCase) || text.EndsWith(".net", StringComparison.CurrentCultureIgnoreCase))
							{
								Process.Start(text);
							}
							else
							{
								text = text.Substring(3, text.Length - 5);
								string[] array = text.Split(new char[]
								{
									'\t'
								});
								if (array.Length >= 2)
								{
									object[] array2 = new object[5];
									array2[0] = array[0];
									if (this.o0O_oO_OO0O.o..Tag is IMBuddy)
									{
										array2[1] = (IMBuddy)this.o0O_oO_OO0O.o..Tag;
									}
									else if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
									{
										string key2 = ((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).o0_O._o_0_0O0.();
										if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(key2))
										{
											array2[1] = this.o0O_oO_OO0O.o..oOo_o____o.o.[key2];
										}
										else if (this.o0O_oO_OO0O.o..oOo_o____o.o..ContainsKey(key2))
										{
											array2[1] = this.o0O_oO_OO0O.o..oOo_o____o.o.[key2];
										}
										else
										{
											array2[1] = null;
										}
									}
									else
									{
										array2[1] = null;
									}
									array2[2] = dataRow;
									array2[3] = SendTypeEnum.ManualFile;
									array2[4] = array[1];
									this.Oooo.__00_O0O_.().Text = "下载中...";
									this.Oooo.__00_O0O_.().Cursor = Cursors.Default;
									this.o0O_oO_OO0O.o..O.ooooO0oO..Add(Conversions.ToInteger(dataRow["_Identify"]));
									new Thread(new ParameterizedThreadStart(this.oOoO.0.)).Start(array2);
								}
							}
						}
					}
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x00091C2C File Offset: 0x0008FE2C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooOOO_O__O._.().Visible = false;
			this.O0._0O0__O.().Visible = false;
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x00091C46 File Offset: 0x0008FE46
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0._0O0__O.().Checked)
			{
				this.O__o0o.__.(0, false, true);
			}
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x00091C5E File Offset: 0x0008FE5E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o._o0O_oO.().Checked)
			{
				this.O__o0o.__.(0, false, true);
			}
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x00091C76 File Offset: 0x0008FE76
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.ooOOO_O__O._.().Checked)
			{
				this.O__o0o.__.(0, false, true);
			}
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x00091C90 File Offset: 0x0008FE90
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0O_oO_OO0O.o. != null)
			{
				bool flag;
				if (Control.ModifierKeys == Keys.Control)
				{
					flag = true;
				}
				if (!(this.o0O_oO_OO0O.o..Tag is o000_oo00o0O) && !(this.o0O_oO_OO0O.o..Tag is OOO_0) && !(this.o0O_oO_OO0O.o..Tag is oOO_O))
				{
					this.oooo_o._000o_.();
					IMBuddy imbuddy = (IMBuddy)this.o0O_oO_OO0O.o..Tag;
					o0oOooOO00o0 o0oOooOO00o = (o0oOooOO00o0)this.o._o0O_oO.().Parent;
					int key = Conversions.ToInteger(this.o._o0O_oO.().Tag);
					string text = o0oOooOO00o.ooOOoO.OO0O0.[key]["Content"].ToString();
					text = text.Substring(2, text.Length - 4);
					if (text.StartsWith("\u0002=(") && text.EndsWith(")="))
					{
						string text2 = OO_00oOO.ProjectPath + "QQClient\\CaptureFiles\\" + text.Substring(3, text.Length - 5);
						if (OO_00oOO.FileSys.FileExists(text2))
						{
							this.O0_0._o0Oo.(text.Substring(3, text.Length - 5));
							object[] parameter = new object[]
							{
								imbuddy,
								text2,
								SendTypeEnum.Capture,
								null,
								flag
							};
							new Thread(new ParameterizedThreadStart(this.o0O_oO_OO0O.o..oOoo0O0.O0.)).Start(parameter);
							return;
						}
					}
					else
					{
						if (imbuddy.OnLine)
						{
							this.o0O_oO_OO0O.o..O000o._0_. = this.o0O_oO_OO0O.o..O000o._0_. + 1;
							this.o0O_oO_OO0O.o..O.Oo0OO00..Add(this.o0O_oO_OO0O.o..O000o._0_., new OOo(imbuddy, text));
							if (Control.ModifierKeys == Keys.Control)
							{
								this.o0O_oO_OO0O.o..Send(imbuddy.Name, string.Concat(new string[]
								{
									"={",
									text,
									"\u0004",
									this.o0O_oO_OO0O.o..O000o._0_..ToString(),
									"}="
								}), true, true);
							}
							else
							{
								this.o0O_oO_OO0O.o..Send(imbuddy.Name, string.Concat(new string[]
								{
									"={",
									text,
									"\u0004",
									this.o0O_oO_OO0O.o..O000o._0_..ToString(),
									"}="
								}), true, false);
							}
						}
						else
						{
							this.o0O_oO_OO0O.o..Send(imbuddy.Name, "={" + text + "}=", true, false);
						}
						this.o0O_oO_OO0O.o..O.oooO___OO.(imbuddy.Name, text, 2, 1, null);
					}
				}
			}
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x00091F34 File Offset: 0x00090134
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			int num;
			if (A_1.KeyCode == Keys.Return && Operators.CompareString(this.O_.o_.().Text, "", true) > 0 && int.TryParse(this.O_.o_.().Text.Trim(), out num))
			{
				num--;
				if (this.o0O_oO_OO0O.o..LoadPage != num && num >= 0 && (double)num < this.o0O_oO_OO0O.o..TotalPages)
				{
					this.O__o0o.__.(num, true, true);
				}
			}
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x00091FAC File Offset: 0x000901AC
		internal void <<EMPTY_NAME>>(string A_0)
		{
			o0oOooOO00o0 o0oOooOO00o = this.Oo_.oOoo00_.();
			o0oOooOO00o.AddItem("\t" + Strings.Format(DateTime.Now, "HH:mm:ss"));
			o0oOooOO00o.SetCellImage(o0oOooOO00o.Rows.Count - 1, 1, this.o0_O000O0.OO00.().Images["info"]);
			o0oOooOO00o.Rows[o0oOooOO00o.Rows.Count - 1].UserData = "1";
			o0oOooOO00o.Rows.Count = o0oOooOO00o.Rows.Count + 1;
			this.Oo_.oOoo00_.()[o0oOooOO00o.Rows.Count - 1, 1] = A_0;
			o0oOooOO00o.Rows[o0oOooOO00o.Rows.Count - 1].UserData = "2";
			o0oOooOO00o.Rows[o0oOooOO00o.Rows.Count - 2].Style = o0oOooOO00o.Styles["System"];
			o0oOooOO00o.Rows[o0oOooOO00o.Rows.Count - 1].Style = o0oOooOO00o.Styles["System"];
			o0oOooOO00o.ShowCell(o0oOooOO00o.Rows.Count - 1, 1);
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x000920F4 File Offset: 0x000902F4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Client_ChangeUserPasswordEventArgs client_ChangeUserPasswordEventArgs = new Client_ChangeUserPasswordEventArgs(this.o0O_oO_OO0O.o.);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_UserChangePassword", new object[]
			{
				client_ChangeUserPasswordEventArgs
			}, true, "项目", false);
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x0009212E File Offset: 0x0009032E
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			this.O0__o_0_o._.().Show(this.o_.OO_o__0O.(), 0, this.o_.OO_o__0O.().Height);
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x0009214D File Offset: 0x0009034D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo0O.oOoO00__O.().PerformClick();
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x0009215C File Offset: 0x0009035C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.OOO00____oo.O.().Text, "", true) > 0)
			{
				base.SuspendLayout();
				string text = this.OOO00____oo.O.().Text;
				this.OOO00____oo.O.().Value = "{!}" + text;
				this.oo0O.oOoO00__O.().PerformClick();
				if (Operators.CompareString(this.OOO00____oo.O.().Text, "", true) > 0)
				{
					this.OOO00____oo.O.().Value = text;
				}
				base.ResumeLayout();
			}
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x000921E0 File Offset: 0x000903E0
		internal void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.o0O_oO_OO0O.o..MenuItems, "", true) > 0)
			{
				this.O.0O_00O.().Items.Clear();
				if (this.o0O_oO_OO0O.o..MenuItems.StartsWith("|"))
				{
					this.O.0O_00O.().Items.Add(this.OoO_0o._O.());
					this.O.0O_00O.().Items.Add(this.O0__o_0_o._.());
					this.O.0O_00O.().Items.Add(this.o__oOoo.0.());
					this.O.0O_00O.().Items.Add(this.oO.o_.());
				}
				foreach (string text in this.o0O_oO_OO0O.o..MenuItems.Split(new char[]
				{
					'|'
				}))
				{
					if (Operators.CompareString(text.Trim(), "", true) > 0)
					{
						this.O.0O_00O.().Items.Add(text).Click += this.oO_00O.Oo00_.;
					}
				}
			}
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x000922F0 File Offset: 0x000904F0
		private void <<EMPTY_NAME>>()
		{
			this.OoO0ooO.0__.(0, "");
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x000922FE File Offset: 0x000904FE
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OoO0ooO.0__.(1, ((ToolStripItem)A_0).Text);
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x00092314 File Offset: 0x00090514
		private void <<EMPTY_NAME>>(int A_0, string A_1)
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			o0oOooOO00o0 o0oOooOO00o;
			if (this.Oo_.oOoo00_.().SelectedIndex == 0)
			{
				o0oOooOO00o = this.Oo_.oOoo00_.();
			}
			else
			{
				o0oOooOO00o = this.oO0o0o.O_0o.();
			}
			if (this.o0O_oO_OO0O.o. != null && this.o0O_oO_OO0O.o. != null)
			{
				if (this.o0O_oO_OO0O.o..Tag is o000_oo00o0O)
				{
					text = ((o000_oo00o0O)this.o0O_oO_OO0O.o..Tag).OOO.0___oO.();
				}
				else if (this.o0O_oO_OO0O.o..Tag is OOO_0)
				{
					text = ((OOO_0)this.o0O_oO_OO0O.o..Tag).oo__o0_O0.o00.();
				}
				else if (this.o0O_oO_OO0O.o..Tag is oOO_O)
				{
					text = ((oOO_O)this.o0O_oO_OO0O.o..Tag).O._0oOOoooOoO.();
				}
				else
				{
					text = ((IMBuddy)this.o0O_oO_OO0O.o..Tag).Name;
				}
			}
			DateTime dateTime;
			int num;
			if (o0oOooOO00o.Row >= 0 && o0oOooOO00o.oO0.o0..ContainsKey(o0oOooOO00o.Row))
			{
				DataRow dataRow = o0oOooOO00o.oO0.o0.[o0oOooOO00o.Row];
				if (Conversions.ToInteger(dataRow["Type"]) == 1)
				{
					text3 = dataRow["Name"].ToString();
				}
				else
				{
					text3 = this.o0O_oO_OO0O.o..Name;
				}
				dateTime = Conversions.ToDate(dataRow["Time"]);
				text2 = dataRow["Content"].ToString();
				if (Operators.CompareString(text2, "", true) > 0 && text2.StartsWith("\u0002=[") && text2.EndsWith("]="))
				{
					text2 = text2.Substring(3, text2.Length - 5);
					num = 1;
				}
				else if (Operators.CompareString(text2, "", true) > 0 && text2.StartsWith("\u0002=(") && text2.EndsWith(")="))
				{
					text2 = text2.Substring(3, text2.Length - 5);
					num = 2;
				}
				else if (text2.StartsWith("\u0002<") && text2.EndsWith(">\u0002"))
				{
					num = 3;
					text2 = text2.Substring(2, text2.Length - 4);
				}
				else if (text2.StartsWith("\u0002|") && text2.EndsWith("|\u0002"))
				{
					num = 4;
					text2 = text2.Substring(2, text2.Length - 4);
				}
				else if (Operators.CompareString(text2, "", true) > 0 && text2.StartsWith("\u0002=?") && text2.EndsWith("?="))
				{
					num = 5;
					text2 = text2.Substring(3, text2.Length - 5);
				}
				else if (Operators.CompareString(text2, "", true) > 0 && text2.StartsWith("\u0002<?") && text2.EndsWith("?>"))
				{
					num = 6;
					text2 = text2.Substring(3, text2.Length - 5);
				}
				else if (text2.StartsWith("\u0002(") && text2.EndsWith(")\u0002"))
				{
					num = 7;
					text2 = text2.Substring(2, text2.Length - 4);
				}
				else if (text2.StartsWith("\u0002{") && text2.EndsWith("}\u0002"))
				{
					num = 8;
					text2 = text2.Substring(2, text2.Length - 4);
				}
				else if (text2.StartsWith("\u0002[") && text2.EndsWith("]\u0002"))
				{
					num = 9;
					text2 = text2.Substring(2, text2.Length - 4);
				}
				else if (text2.StartsWith("\u0002/") && text2.EndsWith("\\\u0002"))
				{
					num = 10;
					text2 = text2.Substring(2, text2.Length - 4);
				}
				else if (text2.StartsWith("http://", StringComparison.CurrentCultureIgnoreCase) || text2.StartsWith("https://", StringComparison.CurrentCultureIgnoreCase) || (text2.StartsWith("www", StringComparison.CurrentCultureIgnoreCase) && text2.Length - text2.Replace(".", "").Length >= 2))
				{
					num = 11;
				}
			}
			if (A_0 == 1)
			{
				CustomMenuClickEventArgs customMenuClickEventArgs = new CustomMenuClickEventArgs(A_1, text, text2, num, text3, dateTime);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "CustomMenuClick", new object[]
				{
					customMenuClickEventArgs
				}, true, "项目", false);
			}
			if (A_0 == 0)
			{
				OpenQQMenuEventArgs openQQMenuEventArgs = new OpenQQMenuEventArgs(text, text2, num, text3, dateTime);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeShowMenu", new object[]
				{
					openQQMenuEventArgs
				}, true, "项目", false);
			}
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x00092763 File Offset: 0x00090963
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o__oOoo.0.().Show(this.ooo__0O00o0_.o.(), 0, this.ooo__0O00o0_.o.().Height);
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x00092782 File Offset: 0x00090982
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O_o_oOO0.0.().Checked = !this.O_o_oOO0.0.().Checked;
			if (this.O_o_oOO0.0.().Checked)
			{
				this.o__oOoo.0.().Checked = false;
			}
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x000927B6 File Offset: 0x000909B6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OoO0OO0.o0Oo_O.().PerformClick();
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x000927C3 File Offset: 0x000909C3
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o__oOoo.0.().Checked = !this.o__oOoo.0.().Checked;
			if (this.o__oOoo.0.().Checked)
			{
				this.O_o_oOO0.0.().Checked = false;
			}
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x000927F7 File Offset: 0x000909F7
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.Oooo.__00_O0O_.().ForeColor = Color.CornflowerBlue;
			this.o0_O.0_0OO_o_.().ForeColor = Color.CornflowerBlue;
			this.OO.00.().ForeColor = Color.CornflowerBlue;
		}

		// Token: 0x040007D1 RID: 2001
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040007D2 RID: 2002
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x040007D3 RID: 2003
		[CompilerGenerated]
		private o0oOooOO00o0 <<EMPTY_NAME>>;

		// Token: 0x040007D4 RID: 2004
		[CompilerGenerated]
		private ImageList <<EMPTY_NAME>>;

		// Token: 0x040007D5 RID: 2005
		[CompilerGenerated]
		private O_O_o_o_O_o <<EMPTY_NAME>>;

		// Token: 0x040007D6 RID: 2006
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040007D7 RID: 2007
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040007D8 RID: 2008
		[CompilerGenerated]
		private o0oOooOO00o0 <<EMPTY_NAME>>;

		// Token: 0x040007D9 RID: 2009
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040007DA RID: 2010
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007DB RID: 2011
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040007DC RID: 2012
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007DD RID: 2013
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007DE RID: 2014
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007DF RID: 2015
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007E0 RID: 2016
		[CompilerGenerated]
		private O_O_o_o_O_o <<EMPTY_NAME>>;

		// Token: 0x040007E1 RID: 2017
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040007E2 RID: 2018
		[CompilerGenerated]
		private Ooo0 <<EMPTY_NAME>>;

		// Token: 0x040007E3 RID: 2019
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x040007E4 RID: 2020
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007E5 RID: 2021
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007E6 RID: 2022
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007E7 RID: 2023
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007E8 RID: 2024
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007E9 RID: 2025
		[CompilerGenerated]
		private ToolTip <<EMPTY_NAME>>;

		// Token: 0x040007EA RID: 2026
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x040007EB RID: 2027
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040007EC RID: 2028
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040007ED RID: 2029
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x040007EE RID: 2030
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040007EF RID: 2031
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040007F0 RID: 2032
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007F1 RID: 2033
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x040007F2 RID: 2034
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040007F3 RID: 2035
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040007F4 RID: 2036
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040007F5 RID: 2037
		[CompilerGenerated]
		private Ooo0 <<EMPTY_NAME>>;

		// Token: 0x040007F6 RID: 2038
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007F7 RID: 2039
		[CompilerGenerated]
		private System.Windows.Forms.Timer <<EMPTY_NAME>>;

		// Token: 0x040007F8 RID: 2040
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040007F9 RID: 2041
		[CompilerGenerated]
		private Panel <<EMPTY_NAME>>;

		// Token: 0x040007FA RID: 2042
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040007FB RID: 2043
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040007FC RID: 2044
		[CompilerGenerated]
		private Panel <<EMPTY_NAME>>;

		// Token: 0x040007FD RID: 2045
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040007FE RID: 2046
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040007FF RID: 2047
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04000800 RID: 2048
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04000801 RID: 2049
		[CompilerGenerated]
		private Panel <<EMPTY_NAME>>;

		// Token: 0x04000802 RID: 2050
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000803 RID: 2051
		[CompilerGenerated]
		private ToolStripSeparator <<EMPTY_NAME>>;

		// Token: 0x04000804 RID: 2052
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000805 RID: 2053
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000806 RID: 2054
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x04000807 RID: 2055
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000808 RID: 2056
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000809 RID: 2057
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x0400080A RID: 2058
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400080B RID: 2059
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400080C RID: 2060
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400080D RID: 2061
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400080E RID: 2062
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x0400080F RID: 2063
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000810 RID: 2064
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000811 RID: 2065
		private OleDbDataAdapter <<EMPTY_NAME>>;

		// Token: 0x04000812 RID: 2066
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000813 RID: 2067
		internal C1TopicLink <<EMPTY_NAME>>;

		// Token: 0x04000814 RID: 2068
		internal O\u3000\u3002 <<EMPTY_NAME>>;

		// Token: 0x04000815 RID: 2069
		internal bool <<EMPTY_NAME>>;

		// Token: 0x020001A0 RID: 416
		// (Invoke) Token: 0x06001460 RID: 5216
		private delegate void O_o_O0(IMBuddy A_0, string A_1, OoO A_2);

		// Token: 0x020001A1 RID: 417
		// (Invoke) Token: 0x06001464 RID: 5220
		public delegate void o_0Oo0o0o_O(DataRow A_0);
	}
}
