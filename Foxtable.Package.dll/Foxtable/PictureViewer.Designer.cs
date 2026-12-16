using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200026D RID: 621
	[DesignerGenerated]
	internal class PictureViewer : UserControl
	{
		// Token: 0x06001D96 RID: 7574 RVA: 0x000BBA4C File Offset: 0x000B9C4C
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.OO0.o0o. != null)
				{
					this.OO0.o0o..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x000BBA8C File Offset: 0x000B9C8C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OO0.o0o. = new Container();
			this.PrevRecord = new Label();
			this.Full = new Label();
			this.Clear = new Label();
			this.Open = new Label();
			this.NextRecord = new Label();
			this.Add = new Label();
			this.Delete = new Label();
			this.C1PictureBox1 = new C1PictureBox();
			this.Panel2 = new Panel();
			this.lblMark = new Label();
			this.Label1 = new Label();
			this.C1PictureBox2 = new C1PictureBox();
			this.PictureSplitContainer = new SplitContainer();
			this.FlowLayoutPanel1 = new FlowLayoutPanel();
			this.SplitContainer = new SplitContainer();
			this.FlowLayoutPanel2 = new FlowLayoutPanel();
			this.Manager = new Label();
			this.Stretch = new Label();
			this.SaveAs = new Label();
			this.lblConnect = new Label();
			this.lblUpdate = new Label();
			this.Timer1 = new System.Windows.Forms.Timer(this.OO0.o0o.);
			((ISupportInitialize)this.C1PictureBox1).BeginInit();
			this.Panel2.SuspendLayout();
			((ISupportInitialize)this.C1PictureBox2).BeginInit();
			this.PictureSplitContainer.Panel1.SuspendLayout();
			this.PictureSplitContainer.Panel2.SuspendLayout();
			this.PictureSplitContainer.SuspendLayout();
			this.SplitContainer.Panel1.SuspendLayout();
			this.SplitContainer.Panel2.SuspendLayout();
			this.SplitContainer.SuspendLayout();
			this.FlowLayoutPanel2.SuspendLayout();
			base.SuspendLayout();
			this.PrevRecord.AutoSize = true;
			this.PrevRecord.Cursor = Cursors.Hand;
			this.PrevRecord.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.PrevRecord.ForeColor = Color.Blue;
			this.PrevRecord.Location = new Point(165, 2);
			this.PrevRecord.Margin = new Padding(0, 0, 1, 0);
			this.PrevRecord.Name = "PrevRecord";
			this.PrevRecord.Size = new Size(41, 12);
			this.PrevRecord.TabIndex = 3;
			this.PrevRecord.Text = "上一条";
			this.PrevRecord.Visible = false;
			this.Full.AutoSize = true;
			this.Full.Cursor = Cursors.Hand;
			this.Full.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.Full.ForeColor = Color.Blue;
			this.Full.Location = new Point(237, 2);
			this.Full.Margin = new Padding(0, 0, 1, 0);
			this.Full.Name = "Full";
			this.Full.Size = new Size(29, 12);
			this.Full.TabIndex = 7;
			this.Full.Text = "全屏";
			this.Clear.AutoSize = true;
			this.Clear.Cursor = Cursors.Hand;
			this.Clear.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.Clear.ForeColor = Color.Blue;
			this.Clear.Location = new Point(93, 2);
			this.Clear.Margin = new Padding(0, 0, 1, 0);
			this.Clear.Name = "Clear";
			this.Clear.Size = new Size(29, 12);
			this.Clear.TabIndex = 6;
			this.Clear.Text = "清除";
			this.Open.AutoSize = true;
			this.Open.Cursor = Cursors.Hand;
			this.Open.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.Open.ForeColor = Color.Blue;
			this.Open.Location = new Point(30, 2);
			this.Open.Margin = new Padding(0, 0, 1, 0);
			this.Open.Name = "Open";
			this.Open.Size = new Size(29, 12);
			this.Open.TabIndex = 4;
			this.Open.Text = "打开";
			this.NextRecord.AutoSize = true;
			this.NextRecord.Cursor = Cursors.Hand;
			this.NextRecord.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.NextRecord.ForeColor = Color.Blue;
			this.NextRecord.Location = new Point(123, 2);
			this.NextRecord.Margin = new Padding(0, 0, 1, 0);
			this.NextRecord.Name = "NextRecord";
			this.NextRecord.Size = new Size(41, 12);
			this.NextRecord.TabIndex = 2;
			this.NextRecord.Text = "下一条";
			this.NextRecord.Visible = false;
			this.Add.AutoSize = true;
			this.Add.Cursor = Cursors.Hand;
			this.Add.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.Add.ForeColor = Color.Blue;
			this.Add.Location = new Point(0, 2);
			this.Add.Margin = new Padding(0, 0, 1, 0);
			this.Add.Name = "Add";
			this.Add.Size = new Size(29, 12);
			this.Add.TabIndex = 1;
			this.Add.Text = "增加";
			this.Delete.AutoSize = true;
			this.Delete.Cursor = Cursors.Hand;
			this.Delete.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.Delete.ForeColor = Color.Blue;
			this.Delete.Location = new Point(63, 2);
			this.Delete.Margin = new Padding(3, 0, 1, 0);
			this.Delete.Name = "Delete";
			this.Delete.Size = new Size(29, 12);
			this.Delete.TabIndex = 0;
			this.Delete.Text = "删除";
			this.C1PictureBox1.Location = new Point(166, 105);
			this.C1PictureBox1.Name = "C1PictureBox1";
			this.C1PictureBox1.Size = new Size(16, 16);
			this.C1PictureBox1.TabIndex = 0;
			this.C1PictureBox1.TabStop = false;
			this.Panel2.AutoScroll = true;
			this.Panel2.AutoSize = true;
			this.Panel2.BackColor = SystemColors.ControlLightLight;
			this.Panel2.Controls.Add(this.lblMark);
			this.Panel2.Controls.Add(this.Label1);
			this.Panel2.Controls.Add(this.C1PictureBox2);
			this.Panel2.Controls.Add(this.C1PictureBox1);
			this.Panel2.Dock = DockStyle.Fill;
			this.Panel2.Location = new Point(0, 0);
			this.Panel2.Name = "Panel2";
			this.Panel2.Size = new Size(420, 332);
			this.Panel2.TabIndex = 2;
			this.lblMark.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.lblMark.AutoSize = true;
			this.lblMark.BackColor = Color.Transparent;
			this.lblMark.Font = new Font("宋体", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.lblMark.ForeColor = Color.Red;
			this.lblMark.Location = new Point(403, 0);
			this.lblMark.Name = "lblMark";
			this.lblMark.Size = new Size(14, 9);
			this.lblMark.TabIndex = 3;
			this.lblMark.Text = "●";
			this.lblMark.Visible = false;
			this.Label1.AutoSize = true;
			this.Label1.Enabled = false;
			this.Label1.Location = new Point(329, 260);
			this.Label1.Name = "Label1";
			this.Label1.Size = new Size(41, 12);
			this.Label1.TabIndex = 2;
			this.Label1.Tag = "DCZLP7b0/P/TOXCc5S0gmTLOoYufE/B5";
			this.Label1.Text = "label1";
			this.Label1.Visible = false;
			this.C1PictureBox2.Anchor = AnchorStyles.None;
			this.C1PictureBox2.Location = new Point(171, 131);
			this.C1PictureBox2.Name = "C1PictureBox2";
			this.C1PictureBox2.Size = new Size(78, 71);
			this.C1PictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
			this.C1PictureBox2.TabIndex = 1;
			this.C1PictureBox2.TabStop = false;
			this.PictureSplitContainer.BackColor = SystemColors.ControlDarkDark;
			this.PictureSplitContainer.Dock = DockStyle.Fill;
			this.PictureSplitContainer.FixedPanel = FixedPanel.Panel2;
			this.PictureSplitContainer.Location = new Point(0, 0);
			this.PictureSplitContainer.Name = "PictureSplitContainer";
			this.PictureSplitContainer.Orientation = Orientation.Horizontal;
			this.PictureSplitContainer.Panel1.Controls.Add(this.Panel2);
			this.PictureSplitContainer.Panel2.AutoScroll = true;
			this.PictureSplitContainer.Panel2.BackColor = SystemColors.ControlLightLight;
			this.PictureSplitContainer.Panel2.Controls.Add(this.FlowLayoutPanel1);
			this.PictureSplitContainer.Panel2Collapsed = true;
			this.PictureSplitContainer.Panel2MinSize = 75;
			this.PictureSplitContainer.Size = new Size(420, 332);
			this.PictureSplitContainer.SplitterDistance = 249;
			this.PictureSplitContainer.TabIndex = 3;
			this.FlowLayoutPanel1.AutoSize = true;
			this.FlowLayoutPanel1.Location = new Point(0, 0);
			this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
			this.FlowLayoutPanel1.Size = new Size(249, 41);
			this.FlowLayoutPanel1.TabIndex = 0;
			this.SplitContainer.Dock = DockStyle.Fill;
			this.SplitContainer.FixedPanel = FixedPanel.Panel2;
			this.SplitContainer.Location = new Point(0, 0);
			this.SplitContainer.Name = "SplitContainer";
			this.SplitContainer.Orientation = Orientation.Horizontal;
			this.SplitContainer.Panel1.Controls.Add(this.PictureSplitContainer);
			this.SplitContainer.Panel1MinSize = 15;
			this.SplitContainer.Panel2.Controls.Add(this.FlowLayoutPanel2);
			this.SplitContainer.Panel2MinSize = 15;
			this.SplitContainer.Size = new Size(420, 354);
			this.SplitContainer.SplitterDistance = 332;
			this.SplitContainer.TabIndex = 4;
			this.FlowLayoutPanel2.Controls.Add(this.Add);
			this.FlowLayoutPanel2.Controls.Add(this.Open);
			this.FlowLayoutPanel2.Controls.Add(this.Delete);
			this.FlowLayoutPanel2.Controls.Add(this.Clear);
			this.FlowLayoutPanel2.Controls.Add(this.NextRecord);
			this.FlowLayoutPanel2.Controls.Add(this.PrevRecord);
			this.FlowLayoutPanel2.Controls.Add(this.Manager);
			this.FlowLayoutPanel2.Controls.Add(this.Full);
			this.FlowLayoutPanel2.Controls.Add(this.Stretch);
			this.FlowLayoutPanel2.Controls.Add(this.SaveAs);
			this.FlowLayoutPanel2.Controls.Add(this.lblConnect);
			this.FlowLayoutPanel2.Controls.Add(this.lblUpdate);
			this.FlowLayoutPanel2.Dock = DockStyle.Fill;
			this.FlowLayoutPanel2.Location = new Point(0, 0);
			this.FlowLayoutPanel2.Name = "FlowLayoutPanel2";
			this.FlowLayoutPanel2.Padding = new Padding(0, 2, 0, 0);
			this.FlowLayoutPanel2.Size = new Size(420, 18);
			this.FlowLayoutPanel2.TabIndex = 10;
			this.Manager.AutoSize = true;
			this.Manager.Cursor = Cursors.Hand;
			this.Manager.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.Manager.ForeColor = Color.Blue;
			this.Manager.Location = new Point(207, 2);
			this.Manager.Margin = new Padding(0, 0, 1, 0);
			this.Manager.Name = "Manager";
			this.Manager.Size = new Size(29, 12);
			this.Manager.TabIndex = 8;
			this.Manager.Text = "管理";
			this.Manager.Visible = false;
			this.Stretch.AutoSize = true;
			this.Stretch.Cursor = Cursors.Hand;
			this.Stretch.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.Stretch.ForeColor = Color.Blue;
			this.Stretch.Location = new Point(267, 2);
			this.Stretch.Margin = new Padding(0, 0, 1, 0);
			this.Stretch.Name = "Stretch";
			this.Stretch.Size = new Size(29, 12);
			this.Stretch.TabIndex = 9;
			this.Stretch.Text = "缩放";
			this.SaveAs.AutoSize = true;
			this.SaveAs.Cursor = Cursors.Hand;
			this.SaveAs.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.SaveAs.ForeColor = Color.Blue;
			this.SaveAs.Location = new Point(297, 2);
			this.SaveAs.Margin = new Padding(0, 0, 1, 0);
			this.SaveAs.Name = "SaveAs";
			this.SaveAs.Size = new Size(29, 12);
			this.SaveAs.TabIndex = 10;
			this.SaveAs.Text = "另存";
			this.lblConnect.AutoSize = true;
			this.lblConnect.Cursor = Cursors.Hand;
			this.lblConnect.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.lblConnect.ForeColor = Color.Blue;
			this.lblConnect.Location = new Point(327, 2);
			this.lblConnect.Margin = new Padding(0, 0, 1, 0);
			this.lblConnect.Name = "lblConnect";
			this.lblConnect.Size = new Size(29, 12);
			this.lblConnect.TabIndex = 11;
			this.lblConnect.Text = "重连";
			this.lblUpdate.AutoSize = true;
			this.lblUpdate.Cursor = Cursors.Hand;
			this.lblUpdate.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.lblUpdate.ForeColor = Color.Blue;
			this.lblUpdate.Location = new Point(357, 2);
			this.lblUpdate.Margin = new Padding(0, 0, 1, 0);
			this.lblUpdate.Name = "lblUpdate";
			this.lblUpdate.Size = new Size(29, 12);
			this.lblUpdate.TabIndex = 12;
			this.lblUpdate.Text = "更新";
			this.Timer1.Enabled = true;
			this.Timer1.Interval = 1000;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.AutoScroll = true;
			base.Controls.Add(this.SplitContainer);
			base.Name = "Oo0.O.O.";
			base.Size = new Size(420, 354);
			base.Tag = "";
			((ISupportInitialize)this.C1PictureBox1).EndInit();
			this.Panel2.ResumeLayout(false);
			this.Panel2.PerformLayout();
			((ISupportInitialize)this.C1PictureBox2).EndInit();
			this.PictureSplitContainer.Panel1.ResumeLayout(false);
			this.PictureSplitContainer.Panel1.PerformLayout();
			this.PictureSplitContainer.Panel2.ResumeLayout(false);
			this.PictureSplitContainer.Panel2.PerformLayout();
			this.PictureSplitContainer.ResumeLayout(false);
			this.SplitContainer.Panel1.ResumeLayout(false);
			this.SplitContainer.Panel2.ResumeLayout(false);
			this.SplitContainer.ResumeLayout(false);
			this.FlowLayoutPanel2.ResumeLayout(false);
			this.FlowLayoutPanel2.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001D98 RID: 7576 RVA: 0x000BCC7D File Offset: 0x000BAE7D
		// (set) Token: 0x06001D99 RID: 7577 RVA: 0x000BCC85 File Offset: 0x000BAE85
		internal virtual Panel Panel2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001D9A RID: 7578 RVA: 0x000BCC8E File Offset: 0x000BAE8E
		// (set) Token: 0x06001D9B RID: 7579 RVA: 0x000BCC98 File Offset: 0x000BAE98
		internal virtual Label PrevRecord
		{
			[CompilerGenerated]
			get
			{
				return this.Oooo0Oo_o00o.o.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ooooO_.0O0oo.);
				Label oooo0Oo_o00o.o. = this.Oooo0Oo_o00o.o.;
				if (oooo0Oo_o00o.o. != null)
				{
					oooo0Oo_o00o.o..Click -= value2;
				}
				this.Oooo0Oo_o00o.o. = value;
				oooo0Oo_o00o.o. = this.Oooo0Oo_o00o.o.;
				if (oooo0Oo_o00o.o. != null)
				{
					oooo0Oo_o00o.o..Click += value2;
				}
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001D9C RID: 7580 RVA: 0x000BCCDB File Offset: 0x000BAEDB
		// (set) Token: 0x06001D9D RID: 7581 RVA: 0x000BCCE4 File Offset: 0x000BAEE4
		internal virtual Label NextRecord
		{
			[CompilerGenerated]
			get
			{
				return this.oOo.OOoOo_OO.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.OoO_o0O_o.O_O.);
				Label label = this.oOo.OOoOo_OO.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.oOo.OOoOo_OO. = value;
				label = this.oOo.OOoOo_OO.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06001D9E RID: 7582 RVA: 0x000BCD27 File Offset: 0x000BAF27
		// (set) Token: 0x06001D9F RID: 7583 RVA: 0x000BCD30 File Offset: 0x000BAF30
		internal virtual Label Add
		{
			[CompilerGenerated]
			get
			{
				return this.Oo_OoO.___0oO.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.O.O0O_0Ooo__.);
				Label oo_OoO.___0oO. = this.Oo_OoO.___0oO.;
				if (oo_OoO.___0oO. != null)
				{
					oo_OoO.___0oO..Click -= value2;
				}
				this.Oo_OoO.___0oO. = value;
				oo_OoO.___0oO. = this.Oo_OoO.___0oO.;
				if (oo_OoO.___0oO. != null)
				{
					oo_OoO.___0oO..Click += value2;
				}
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x000BCD73 File Offset: 0x000BAF73
		// (set) Token: 0x06001DA1 RID: 7585 RVA: 0x000BCD7C File Offset: 0x000BAF7C
		internal virtual Label Delete
		{
			[CompilerGenerated]
			get
			{
				return this.OOoo_o0o__.0.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.o0_.O_.);
				Label oooo_o0o__.0. = this.OOoo_o0o__.0.;
				if (oooo_o0o__.0. != null)
				{
					oooo_o0o__.0..Click -= value2;
				}
				this.OOoo_o0o__.0. = value;
				oooo_o0o__.0. = this.OOoo_o0o__.0.;
				if (oooo_o0o__.0. != null)
				{
					oooo_o0o__.0..Click += value2;
				}
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001DA2 RID: 7586 RVA: 0x000BCDBF File Offset: 0x000BAFBF
		// (set) Token: 0x06001DA3 RID: 7587 RVA: 0x000BCDC8 File Offset: 0x000BAFC8
		internal virtual Label Open
		{
			[CompilerGenerated]
			get
			{
				return this.o__O_0o_oo.0.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.O_oooO_._000.);
				Label label = this.o__O_0o_oo.0.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.o__O_0o_oo.0. = value;
				label = this.o__O_0o_oo.0.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06001DA4 RID: 7588 RVA: 0x000BCE0B File Offset: 0x000BB00B
		// (set) Token: 0x06001DA5 RID: 7589 RVA: 0x000BCE13 File Offset: 0x000BB013
		internal virtual SplitContainer PictureSplitContainer { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x000BCE1C File Offset: 0x000BB01C
		// (set) Token: 0x06001DA7 RID: 7591 RVA: 0x000BCE24 File Offset: 0x000BB024
		internal virtual FlowLayoutPanel FlowLayoutPanel1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06001DA8 RID: 7592 RVA: 0x000BCE2D File Offset: 0x000BB02D
		// (set) Token: 0x06001DA9 RID: 7593 RVA: 0x000BCE38 File Offset: 0x000BB038
		internal virtual C1PictureBox C1PictureBox1
		{
			[CompilerGenerated]
			get
			{
				return this.OO.O0_o___0O.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.O0000.00o0_.);
				MouseEventHandler value3 = new MouseEventHandler(this.oOoO.O00.);
				MouseEventHandler value4 = new MouseEventHandler(this.O___Oo_Oo.o0.);
				EventHandler value5 = new EventHandler(this.oOoO.O00.);
				C1PictureBox oo.O0_o___0O. = this.OO.O0_o___0O.;
				if (oo.O0_o___0O. != null)
				{
					oo.O0_o___0O..MouseDown -= value2;
					oo.O0_o___0O..MouseMove -= value3;
					oo.O0_o___0O..MouseUp -= value4;
					oo.O0_o___0O..DoubleClick -= value5;
				}
				this.OO.O0_o___0O. = value;
				oo.O0_o___0O. = this.OO.O0_o___0O.;
				if (oo.O0_o___0O. != null)
				{
					oo.O0_o___0O..MouseDown += value2;
					oo.O0_o___0O..MouseMove += value3;
					oo.O0_o___0O..MouseUp += value4;
					oo.O0_o___0O..DoubleClick += value5;
				}
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06001DAA RID: 7594 RVA: 0x000BCED8 File Offset: 0x000BB0D8
		// (set) Token: 0x06001DAB RID: 7595 RVA: 0x000BCEE0 File Offset: 0x000BB0E0
		internal virtual Label Clear
		{
			[CompilerGenerated]
			get
			{
				return this.OOO_O.0o_o0o.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.O.0o00o.);
				Label ooo_O.0o_o0o. = this.OOO_O.0o_o0o.;
				if (ooo_O.0o_o0o. != null)
				{
					ooo_O.0o_o0o..Click -= value2;
				}
				this.OOO_O.0o_o0o. = value;
				ooo_O.0o_o0o. = this.OOO_O.0o_o0o.;
				if (ooo_O.0o_o0o. != null)
				{
					ooo_O.0o_o0o..Click += value2;
				}
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06001DAC RID: 7596 RVA: 0x000BCF23 File Offset: 0x000BB123
		// (set) Token: 0x06001DAD RID: 7597 RVA: 0x000BCF2C File Offset: 0x000BB12C
		internal virtual Label Full
		{
			[CompilerGenerated]
			get
			{
				return this.O_.000_O_.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.oOO00.__00OOO.);
				Label o_.000_O_. = this.O_.000_O_.;
				if (o_.000_O_. != null)
				{
					o_.000_O_..Click -= value2;
				}
				this.O_.000_O_. = value;
				o_.000_O_. = this.O_.000_O_.;
				if (o_.000_O_. != null)
				{
					o_.000_O_..Click += value2;
				}
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06001DAE RID: 7598 RVA: 0x000BCF6F File Offset: 0x000BB16F
		// (set) Token: 0x06001DAF RID: 7599 RVA: 0x000BCF77 File Offset: 0x000BB177
		internal virtual SplitContainer SplitContainer { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06001DB0 RID: 7600 RVA: 0x000BCF80 File Offset: 0x000BB180
		// (set) Token: 0x06001DB1 RID: 7601 RVA: 0x000BCF88 File Offset: 0x000BB188
		internal virtual Label Manager
		{
			[CompilerGenerated]
			get
			{
				return this.o_Oo0_o_._OO.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.oO0_o__.Oo.);
				Label label = this.o_Oo0_o_._OO.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.o_Oo0_o_._OO. = value;
				label = this.o_Oo0_o_._OO.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06001DB2 RID: 7602 RVA: 0x000BCFCB File Offset: 0x000BB1CB
		// (set) Token: 0x06001DB3 RID: 7603 RVA: 0x000BCFD4 File Offset: 0x000BB1D4
		internal virtual Label Stretch
		{
			[CompilerGenerated]
			get
			{
				return this.o_00O.0.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.OOoo0o00._oOO.);
				Label label = this.o_00O.0.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.o_00O.0. = value;
				label = this.o_00O.0.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06001DB4 RID: 7604 RVA: 0x000BD017 File Offset: 0x000BB217
		// (set) Token: 0x06001DB5 RID: 7605 RVA: 0x000BD01F File Offset: 0x000BB21F
		internal virtual FlowLayoutPanel FlowLayoutPanel2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06001DB6 RID: 7606 RVA: 0x000BD028 File Offset: 0x000BB228
		// (set) Token: 0x06001DB7 RID: 7607 RVA: 0x000BD030 File Offset: 0x000BB230
		internal virtual Label SaveAs
		{
			[CompilerGenerated]
			get
			{
				return this.o.O_OOo_.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.oOO_OOO_.OO.);
				Label label = this.o.O_OOo_.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.o.O_OOo_. = value;
				label = this.o.O_OOo_.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001DB8 RID: 7608 RVA: 0x000BD073 File Offset: 0x000BB273
		// (set) Token: 0x06001DB9 RID: 7609 RVA: 0x000BD07C File Offset: 0x000BB27C
		internal virtual System.Windows.Forms.Timer Timer1
		{
			[CompilerGenerated]
			get
			{
				return this.OO0.o0o.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.O.__00.);
				System.Windows.Forms.Timer oo0.o0o. = this.OO0.o0o.;
				if (oo0.o0o. != null)
				{
					oo0.o0o..Tick -= value2;
				}
				this.OO0.o0o. = value;
				oo0.o0o. = this.OO0.o0o.;
				if (oo0.o0o. != null)
				{
					oo0.o0o..Tick += value2;
				}
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06001DBA RID: 7610 RVA: 0x000BD0BF File Offset: 0x000BB2BF
		// (set) Token: 0x06001DBB RID: 7611 RVA: 0x000BD0C8 File Offset: 0x000BB2C8
		internal virtual Label lblConnect
		{
			[CompilerGenerated]
			get
			{
				return this.O.Oo__OoOO.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ooOO.oO__0O.);
				Label o.Oo__OoOO. = this.O.Oo__OoOO.;
				if (o.Oo__OoOO. != null)
				{
					o.Oo__OoOO..Click -= value2;
				}
				this.O.Oo__OoOO. = value;
				o.Oo__OoOO. = this.O.Oo__OoOO.;
				if (o.Oo__OoOO. != null)
				{
					o.Oo__OoOO..Click += value2;
				}
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06001DBC RID: 7612 RVA: 0x000BD10B File Offset: 0x000BB30B
		// (set) Token: 0x06001DBD RID: 7613 RVA: 0x000BD114 File Offset: 0x000BB314
		internal virtual Label lblUpdate
		{
			[CompilerGenerated]
			get
			{
				return this.o_oO.O_oo0_o_.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.o0Oo0ooO0_.o.);
				Label label = this.o_oO.O_oo0_o_.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.o_oO.O_oo0_o_. = value;
				label = this.o_oO.O_oo0_o_.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001DBE RID: 7614 RVA: 0x000BD157 File Offset: 0x000BB357
		// (set) Token: 0x06001DBF RID: 7615 RVA: 0x000BD160 File Offset: 0x000BB360
		internal virtual C1PictureBox C1PictureBox2
		{
			[CompilerGenerated]
			get
			{
				return this.o0o_.0o__.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.oOoO.O00.);
				C1PictureBox c1PictureBox = this.o0o_.0o__.;
				if (c1PictureBox != null)
				{
					c1PictureBox.DoubleClick -= value2;
				}
				this.o0o_.0o__. = value;
				c1PictureBox = this.o0o_.0o__.;
				if (c1PictureBox != null)
				{
					c1PictureBox.DoubleClick += value2;
				}
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001DC0 RID: 7616 RVA: 0x000BD1A3 File Offset: 0x000BB3A3
		// (set) Token: 0x06001DC1 RID: 7617 RVA: 0x000BD1AB File Offset: 0x000BB3AB
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06001DC2 RID: 7618 RVA: 0x000BD1B4 File Offset: 0x000BB3B4
		// (set) Token: 0x06001DC3 RID: 7619 RVA: 0x000BD1BC File Offset: 0x000BB3BC
		internal virtual Label lblMark
		{
			[CompilerGenerated]
			get
			{
				return this.Oo_._oOO0.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.o.0O_o.);
				Label oo_._oOO0. = this.Oo_._oOO0.;
				if (oo_._oOO0. != null)
				{
					oo_._oOO0..ForeColorChanged -= value2;
				}
				this.Oo_._oOO0. = value;
				oo_._oOO0. = this.Oo_._oOO0.;
				if (oo_._oOO0. != null)
				{
					oo_._oOO0..ForeColorChanged += value2;
				}
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x000BD1FF File Offset: 0x000BB3FF
		// (set) Token: 0x06001DC5 RID: 7621 RVA: 0x000BD208 File Offset: 0x000BB408
		private virtual FTPClient _FTPClient
		{
			[CompilerGenerated]
			get
			{
				return this.OO.O0_o___0O.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				FTPClient.o00o_O a_ = new FTPClient.o00o_O(this.OO_O.0oO.);
				FTPClient.o_O000O_0oo0 a_2 = new FTPClient.o_O000O_0oo0(this.OO_O.0oO.);
				FTPClient.oOOooO__0_00 a_3 = new FTPClient.oOOooO__0_00(this.OO_O.0oO.);
				FTPClient.oo00_0Oo0o0 a_4 = new FTPClient.oo00_0Oo0o0(this.OO_O.0oO.);
				FTPClient oo.O0_o___0O. = this.OO.O0_o___0O.;
				if (oo.O0_o___0O. != null)
				{
					oo.O0_o___0O..DownloadCompleted -= a_;
					oo.O0_o___0O..DownloadError -= a_2;
					oo.O0_o___0O..FileCompared -= a_3;
					oo.O0_o___0O..ServerConnected -= a_4;
				}
				this.OO.O0_o___0O. = value;
				oo.O0_o___0O. = this.OO.O0_o___0O.;
				if (oo.O0_o___0O. != null)
				{
					oo.O0_o___0O..DownloadCompleted += a_;
					oo.O0_o___0O..DownloadError += a_2;
					oo.O0_o___0O..FileCompared += a_3;
					oo.O0_o___0O..ServerConnected += a_4;
				}
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06001DC6 RID: 7622 RVA: 0x000BD2A8 File Offset: 0x000BB4A8
		// (set) Token: 0x06001DC7 RID: 7623 RVA: 0x000BD2B0 File Offset: 0x000BB4B0
		private virtual Binding bdm
		{
			[CompilerGenerated]
			get
			{
				return this.OO.O0_o___0O.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ConvertEventHandler value2 = new ConvertEventHandler(this.O___Oo_Oo.o0.);
				Binding oo.O0_o___0O. = this.OO.O0_o___0O.;
				if (oo.O0_o___0O. != null)
				{
					oo.O0_o___0O..Parse -= value2;
				}
				this.OO.O0_o___0O. = value;
				oo.O0_o___0O. = this.OO.O0_o___0O.;
				if (oo.O0_o___0O. != null)
				{
					oo.O0_o___0O..Parse += value2;
				}
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06001DC8 RID: 7624 RVA: 0x000BD2F3 File Offset: 0x000BB4F3
		// (set) Token: 0x06001DC9 RID: 7625 RVA: 0x000BD2FC File Offset: 0x000BB4FC
		private virtual PictureBox Box
		{
			[CompilerGenerated]
			get
			{
				return this.OO.O0_o___0O.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				AsyncCompletedEventHandler value2 = new AsyncCompletedEventHandler(this.O.O_0ooO_00O.);
				PictureBox oo.O0_o___0O. = this.OO.O0_o___0O.;
				if (oo.O0_o___0O. != null)
				{
					oo.O0_o___0O..LoadCompleted -= value2;
				}
				this.OO.O0_o___0O. = value;
				oo.O0_o___0O. = this.OO.O0_o___0O.;
				if (oo.O0_o___0O. != null)
				{
					oo.O0_o___0O..LoadCompleted += value2;
				}
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06001DCA RID: 7626 RVA: 0x000BD340 File Offset: 0x000BB540
		// (remove) Token: 0x06001DCB RID: 7627 RVA: 0x000BD378 File Offset: 0x000BB578
		public event PictureViewer.oOoO SelectedItemChanged
		{
			[CompilerGenerated]
			add
			{
				PictureViewer.oOoO oOoO = this.oooO.o0_.;
				PictureViewer.oOoO oOoO2;
				do
				{
					oOoO2 = oOoO;
					PictureViewer.oOoO value2 = (PictureViewer.oOoO)Delegate.Combine(oOoO2, value);
					oOoO = Interlocked.CompareExchange<PictureViewer.oOoO>(ref this.oooO.o0_., value2, oOoO2);
				}
				while (oOoO != oOoO2);
			}
			[CompilerGenerated]
			remove
			{
				PictureViewer.oOoO oOoO = this.oooO.o0_.;
				PictureViewer.oOoO oOoO2;
				do
				{
					oOoO2 = oOoO;
					PictureViewer.oOoO value2 = (PictureViewer.oOoO)Delegate.Remove(oOoO2, value);
					oOoO = Interlocked.CompareExchange<PictureViewer.oOoO>(ref this.oooO.o0_., value2, oOoO2);
				}
				while (oOoO != oOoO2);
			}
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x000BD3B0 File Offset: 0x000BB5B0
		internal PictureViewer()
		{
			base.ParentChanged += this.OoOO.OO.;
			this.OO0.o0o. = new List<string>();
			this.o.o0__0. = true;
			this.OOO_O.0o_o0o. = true;
			this.Oo_o0O.oOo_. = true;
			this.Box = new PictureBox();
			this.o0Oo0ooO0_.o.();
			this.SizeMode = PictureBoxSizeMode.Zoom;
			this.Label1.Tag = o__Oo__OOO0_.DecryptText(this.Label1.Tag.ToString(), "me", "me");
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001DCD RID: 7629 RVA: 0x000BD437 File Offset: 0x000BB637
		private Binding bd
		{
			get
			{
				if (base.DataBindings.Count > 0)
				{
					this.bdm = base.DataBindings[0];
				}
				else
				{
					this.bdm = null;
				}
				return this.bdm;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06001DCE RID: 7630 RVA: 0x000BD468 File Offset: 0x000BB668
		// (set) Token: 0x06001DCF RID: 7631 RVA: 0x000BD470 File Offset: 0x000BB670
		internal FTPClient FTPclient
		{
			get
			{
				return this._FTPClient;
			}
			set
			{
				if (value != null)
				{
					this._FTPClient = new FTPClient();
					this._FTPClient.Host = value.Host;
					this._FTPClient.Account = value.Account;
					this._FTPClient.Password = value.Password;
					this._FTPClient.Port = value.Port;
					this._FTPClient.UTF8 = value.UTF8;
					this._FTPClient.RootDir = value.RootDir;
				}
				else
				{
					this._FTPClient = null;
				}
				if (base.Parent != null)
				{
					try
					{
						foreach (object obj in this.FlowLayoutPanel1.Controls)
						{
							((PictureViewer.oO000oOO)obj).set_Canceled(false);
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
					if (this._FTPClient == null)
					{
						this.lblConnect.Visible = false;
						this.lblUpdate.Visible = false;
					}
					else
					{
						this.lblConnect.Visible = true;
						this.lblUpdate.Visible = true;
						if (!this.AutoDownLoad)
						{
							this.lblUpdate.Visible = false;
						}
					}
				}
				this.Manager.Visible = (value != null);
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06001DD0 RID: 7632 RVA: 0x000BD5B4 File Offset: 0x000BB7B4
		private BindingManagerBase bm
		{
			get
			{
				BindingManagerBase result;
				if (base.DataBindings.Count > 0)
				{
					result = base.DataBindings[0].BindingManagerBase;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06001DD1 RID: 7633 RVA: 0x000BD5E6 File Offset: 0x000BB7E6
		// (set) Token: 0x06001DD2 RID: 7634 RVA: 0x000BD5EE File Offset: 0x000BB7EE
		internal bool AutoDownLoad
		{
			get
			{
				return this.OOO_O.0o_o0o.;
			}
			set
			{
				this.OOO_O.0o_o0o. = value;
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06001DD3 RID: 7635 RVA: 0x000BD5F7 File Offset: 0x000BB7F7
		// (set) Token: 0x06001DD4 RID: 7636 RVA: 0x000BD5FF File Offset: 0x000BB7FF
		internal bool AutoUpdate
		{
			get
			{
				return this.Oo_o0O.oOo_.;
			}
			set
			{
				this.Oo_o0O.oOo_. = value;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001DD5 RID: 7637 RVA: 0x000BD608 File Offset: 0x000BB808
		// (set) Token: 0x06001DD6 RID: 7638 RVA: 0x000BD610 File Offset: 0x000BB810
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.Oooo0Oo_o00o.o.;
			}
			set
			{
				this.Oooo0Oo_o00o.o. = value;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001DD7 RID: 7639 RVA: 0x000BD619 File Offset: 0x000BB819
		// (set) Token: 0x06001DD8 RID: 7640 RVA: 0x000BD628 File Offset: 0x000BB828
		public PictureBoxSizeMode SizeMode
		{
			get
			{
				return this.C1PictureBox1.SizeMode;
			}
			set
			{
				this.C1PictureBox1.SizeMode = value;
				switch (value)
				{
				case PictureBoxSizeMode.Normal:
				case PictureBoxSizeMode.StretchImage:
				case PictureBoxSizeMode.CenterImage:
				case PictureBoxSizeMode.Zoom:
					this.C1PictureBox1.Dock = DockStyle.Fill;
					return;
				case PictureBoxSizeMode.AutoSize:
					this.C1PictureBox1.Dock = DockStyle.None;
					this.oOoO.O00.();
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001DD9 RID: 7641 RVA: 0x000BD67D File Offset: 0x000BB87D
		// (set) Token: 0x06001DDA RID: 7642 RVA: 0x000BD688 File Offset: 0x000BB888
		public string ImageFiles
		{
			get
			{
				return this.O_0_.0O0O0O_00.;
			}
			set
			{
				if (this.lblMark.Parent != null)
				{
					this.lblMark.Parent.Controls.Remove(this.lblMark);
				}
				if (!this.C1PictureBox1.Visible)
				{
					this.C1PictureBox1.Visible = true;
				}
				if (this.C1PictureBox2.Visible)
				{
					this.C1PictureBox2.Visible = false;
				}
				if (Operators.CompareString(this.O_0_.0O0O0O_00., value, true) != 0)
				{
					this.O_0_.0O0O0O_00. = value;
					this.OO0.o0o..Clear();
					if (Operators.CompareString(value, "", true) > 0)
					{
						this.OO0.o0o..AddRange(value.Split(new char[]
						{
							'\n',
							'\r'
						}, StringSplitOptions.RemoveEmptyEntries));
					}
					if (this.C1PictureBox1.Image != null)
					{
						this.C1PictureBox1.Image.Dispose();
						this.C1PictureBox1.Image = null;
					}
					this.C1PictureBox1.Tag = null;
					if (this.FTPclient != null && this.FTPclient.AsyncState == o__o0_O0.Oo.00_.)
					{
						this.FTPclient.oO_o_ooo.__0O.();
					}
					try
					{
						foreach (object obj in this.FlowLayoutPanel1.Controls)
						{
							PictureViewer.oO000oOO oO000oOO = (PictureViewer.oO000oOO)obj;
							if (oO000oOO.get_Completed() && oO000oOO.Image != null && oO000oOO.Image != O00O0_oo_.oO_0_O.0OoOo.() && oO000oOO.Image != oO000oOO.ErrorImage)
							{
								oO000oOO.Image.Dispose();
								oO000oOO.Image = null;
							}
							oO000oOO.Dispose();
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
					this.FlowLayoutPanel1.Controls.Clear();
					if (this.FTPclient == null || this.AutoDownLoad)
					{
						this.PictureSplitContainer.Panel2Collapsed = (this.OO0.o0o..Count <= 1);
					}
					else
					{
						this.PictureSplitContainer.Panel2Collapsed = false;
					}
					this.o.o0__0. = 0;
					this.o._OoO__0O__. = true;
					GC.Collect();
				}
			}
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x000BD888 File Offset: 0x000BBA88
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num6;
			object obj7;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (base.FindForm() != null && (this.FTPclient == null || !this.FTPclient.oO0O._0OOO0_O.))
				{
					goto IL_88;
				}
				IL_26:
				num2 = 3;
				Application.Idle -= this.O_.0O_0_o_.;
				IL_39:
				num2 = 4;
				NetworkChange.NetworkAvailabilityChanged -= this.o.0O_o.;
				IL_4C:
				num2 = 5;
				NetworkChange.NetworkAddressChanged -= this.o0Oo.oo0oo000.;
				IL_5F:
				num2 = 6;
				if (this.FTPclient == null)
				{
					goto IL_7AB;
				}
				IL_6C:
				num2 = 7;
				this.FTPclient.Connected = false;
				IL_7A:
				num2 = 8;
				this.FTPclient = null;
				goto IL_7AB;
				IL_88:
				num2 = 10;
				IEnumerator enumerator = this.FlowLayoutPanel1.Controls.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					PictureViewer.oO000oOO oO000oOO = (PictureViewer.oO000oOO)obj;
					IL_AE:
					num2 = 11;
					if (oO000oOO.Controls.Count > 0)
					{
						IL_C3:
						num2 = 12;
						if (this.C1PictureBox1.Tag == oO000oOO)
						{
							IL_D5:
							num2 = 13;
							if (oO000oOO.Controls[0].ForeColor != Color.Blue)
							{
								IL_F6:
								num2 = 14;
								oO000oOO.Controls[0].ForeColor = Color.Blue;
							}
						}
						else
						{
							IL_112:
							num2 = 16;
							if (oO000oOO.Controls[0].ForeColor != SystemColors.ControlText)
							{
								IL_133:
								num2 = 17;
								oO000oOO.Controls[0].ForeColor = SystemColors.ControlText;
							}
						}
					}
					IL_14D:
					num2 = 18;
				}
				IL_15B:
				num2 = 19;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_171:
				num2 = 20;
				if (!base.CanFocus)
				{
					goto IL_7AB;
				}
				IL_17F:
				num2 = 22;
				if (this.o.o0__0. > this.OO0.o0o..Count - 1)
				{
					goto IL_1EE;
				}
				IL_197:
				num2 = 23;
				if (this.FTPclient != null)
				{
					goto IL_1BE;
				}
				IL_1A2:
				num2 = 24;
				this.O000.OO0_o_0_.(this.OO0.o0o.[this.o.o0__0.]);
				goto IL_1D8;
				IL_1BE:
				num2 = 26;
				this.o_oO0.0o0_0.(this.OO0.o0o.[this.o.o0__0.]);
				IL_1D8:
				num2 = 27;
				this.o.o0__0.++;
				goto IL_7AB;
				IL_1EE:
				num2 = 30;
				if (this.C1PictureBox1.Tag != null || this.FTPclient != null)
				{
					goto IL_2CB;
				}
				IL_20C:
				num2 = 31;
				IEnumerator enumerator2 = this.FlowLayoutPanel1.Controls.GetEnumerator();
				int num3;
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					PictureViewer.oO000oOO oO000oOO2 = (PictureViewer.oO000oOO)obj2;
					IL_231:
					num2 = 32;
					if (!oO000oOO2.get_Canceled())
					{
						IL_23D:
						num2 = 33;
						num3 = 1;
						break;
					}
					IL_245:
					num2 = 35;
				}
				IL_251:
				num2 = 36;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
				IL_269:
				num2 = 37;
				if (num3 != 0)
				{
					goto IL_2CB;
				}
				IL_270:
				num2 = 38;
				IEnumerator enumerator3 = this.FlowLayoutPanel1.Controls.GetEnumerator();
				IL_2AA:
				if (enumerator3.MoveNext())
				{
					PictureViewer.oO000oOO a_ = (PictureViewer.oO000oOO)enumerator3.Current;
					IL_295:
					num2 = 39;
					this.o00o_O0_.O00.(a_, new EventArgs());
				}
				IL_2B3:
				num2 = 42;
				if (enumerator3 is IDisposable)
				{
					(enumerator3 as IDisposable).Dispose();
				}
				IL_2CB:
				num2 = 43;
				if (this.oo.oo0o0.)
				{
					goto IL_42F;
				}
				IL_2D9:
				num2 = 44;
				IEnumerator enumerator4 = this.FlowLayoutPanel1.Controls.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					object obj3 = enumerator4.Current;
					PictureViewer.oO000oOO oO000oOO3 = (PictureViewer.oO000oOO)obj3;
					IL_301:
					num2 = 45;
					string text = oO000oOO3.Tag.ToString();
					IL_312:
					num2 = 46;
					if (this.FTPclient != null)
					{
						IL_31D:
						num2 = 47;
						text = OO_00oOO.ProjectPath + "RemoteFiles\\" + text.Replace("/", "\\").Trim(new char[]
						{
							'\\'
						});
					}
					IL_352:
					num2 = 48;
					if (oO000oOO3.get_DownLoadState() == PictureViewer.O__o.DownLoadByOther)
					{
						IL_35F:
						num2 = 49;
						if (OO_00oOO.FileSys.FileExists(text))
						{
							IL_370:
							num2 = 50;
							oO000oOO3.set_DownLoadState(PictureViewer.O__o.DownLoaded);
							IL_37B:
							num2 = 51;
							oO000oOO3.set_Canceled(false);
							IL_386:
							num2 = 52;
							oO000oOO3.set_Completed(false);
							IL_391:
							num2 = 53;
							oO000oOO3.set_Compared(true);
							break;
						}
					}
					IL_39E:
					num2 = 55;
					if (!oO000oOO3.get_Completed() && !oO000oOO3.get_Canceled() && oO000oOO3.Tag != null)
					{
						IL_3BC:
						num2 = 56;
						if (OO_00oOO.FileSys.FileExists(text))
						{
							IL_3CD:
							num2 = 57;
							oO000oOO3.Controls.Clear();
							IL_3DC:
							num2 = 58;
							this.oo.oo0o0. = true;
							IL_3E6:
							num2 = 59;
							this.Box.Tag = oO000oOO3;
							IL_3F6:
							num2 = 60;
							this.Box.LoadAsync(text);
							break;
						}
					}
					IL_408:
					num2 = 62;
				}
				IL_417:
				num2 = 63;
				if (enumerator4 is IDisposable)
				{
					(enumerator4 as IDisposable).Dispose();
				}
				IL_42F:
				num2 = 64;
				if (this.oO._00_o0oooo. || !this.AutoDownLoad || this.FTPclient == null || this.FTPclient.AsyncState != o__o0_O0.O0oo.0. || this.O._oo0oooO_.)
				{
					goto IL_7AB;
				}
				IL_46E:
				num2 = 65;
				int num4 = 0;
				IL_474:
				num2 = 66;
				IEnumerator enumerator5 = this.FlowLayoutPanel1.Controls.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					object obj4 = enumerator5.Current;
					PictureViewer.oO000oOO oO000oOO4 = (PictureViewer.oO000oOO)obj4;
					IL_499:
					num2 = 67;
					if (oO000oOO4.get_DownLoadState() == PictureViewer.O__o.DownLoading)
					{
						IL_4A6:
						num2 = 68;
						num4++;
						break;
					}
					IL_4B1:
					num2 = 70;
				}
				IL_4BD:
				num2 = 71;
				if (enumerator5 is IDisposable)
				{
					(enumerator5 as IDisposable).Dispose();
				}
				IL_4D5:
				num2 = 72;
				if (num4 != 0)
				{
					goto IL_7AB;
				}
				IL_4DF:
				num2 = 73;
				IEnumerator enumerator6 = this.FlowLayoutPanel1.Controls.GetEnumerator();
				while (enumerator6.MoveNext())
				{
					object obj5 = enumerator6.Current;
					PictureViewer.oO000oOO oO000oOO5 = (PictureViewer.oO000oOO)obj5;
					IL_507:
					num2 = 74;
					if (oO000oOO5.get_DownLoadState() == PictureViewer.O__o.Waiting)
					{
						IL_516:
						num2 = 75;
						string text2 = oO000oOO5.Tag.ToString();
						IL_527:
						num2 = 76;
						string text3 = OO_00oOO.ProjectPath + "RemoteFiles\\" + text2.Replace("/", "\\").Trim(new char[]
						{
							'\\'
						});
						IL_55C:
						num2 = 77;
						if (O00O0_oo_.o0_.0..Contains(text2.ToLower()))
						{
							IL_572:
							num2 = 78;
							oO000oOO5.set_DownLoadState(PictureViewer.O__o.DownLoadByOther);
						}
						else
						{
							IL_582:
							num2 = 80;
							if (!OO_00oOO.FileSys.FileExists(text3) || oO000oOO5.get_Redownload())
							{
								IL_59F:
								num2 = 81;
								string parentPath = OO_00oOO.FileSys.GetParentPath(text3);
								IL_5B0:
								num2 = 82;
								if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
								{
									IL_5C1:
									num2 = 83;
									OO_00oOO.FileSys.CreateDirectory(parentPath);
								}
								IL_5D0:
								num2 = 84;
								oO000oOO5.Controls.Clear();
								IL_5DF:
								num2 = 85;
								oO000oOO5.SizeMode = PictureBoxSizeMode.CenterImage;
								IL_5EA:
								num2 = 86;
								oO000oOO5.Image = O00O0_oo_.oO_0_O.0OoOo.();
								IL_5F9:
								num2 = 87;
								oO000oOO5.set_DownLoadState(PictureViewer.O__o.DownLoading);
								IL_604:
								num2 = 88;
								this.O._oo0oooO_. = true;
								IL_60E:
								num2 = 89;
								if (this.OO0.o0o..Count == 1 || this.C1PictureBox1.Tag == oO000oOO5)
								{
									IL_62E:
									num2 = 90;
									this.C1PictureBox1.Visible = false;
									IL_63D:
									num2 = 91;
									this.C1PictureBox2.Visible = true;
									IL_64C:
									num2 = 92;
									this.C1PictureBox2.Image = O00O0_oo_.oO_0_O.0OoOo.();
								}
								IL_65F:
								num2 = 93;
								O00O0_oo_.o0_.0..Add(text2.ToLower());
								IL_673:
								num2 = 94;
								this.o0OO_._OO. = text2.ToLower();
								IL_683:
								num2 = 95;
								this.FTPclient.O0o._0.(text2, text3, false);
								break;
							}
						}
					}
					IL_698:
					num2 = 97;
				}
				IL_6A7:
				num2 = 98;
				if (enumerator6 is IDisposable)
				{
					(enumerator6 as IDisposable).Dispose();
				}
				IL_6BF:
				num2 = 99;
				if (this.O._oo0oooO_. || !this.AutoUpdate)
				{
					goto IL_7AB;
				}
				IL_6D8:
				num2 = 100;
				IEnumerator enumerator7 = this.FlowLayoutPanel1.Controls.GetEnumerator();
				while (enumerator7.MoveNext())
				{
					object obj6 = enumerator7.Current;
					PictureViewer.oO000oOO oO000oOO6 = (PictureViewer.oO000oOO)obj6;
					IL_700:
					num2 = 101;
					if (oO000oOO6.get_Completed() && !oO000oOO6.get_Compared())
					{
						IL_715:
						num2 = 102;
						string text4 = oO000oOO6.Tag.ToString();
						IL_726:
						num2 = 103;
						string a_2 = OO_00oOO.ProjectPath + "RemoteFiles\\" + text4.Replace("/", "\\").Trim(new char[]
						{
							'\\'
						});
						IL_75B:
						num2 = 104;
						oO000oOO6.set_Compared(true);
						IL_766:
						num2 = 105;
						this.O._oo0oooO_. = true;
						IL_770:
						num2 = 106;
						this.FTPclient.o_O0oo.O___0.(text4, a_2);
						break;
					}
					IL_784:
					num2 = 108;
				}
				IL_793:
				num2 = 109;
				if (enumerator7 is IDisposable)
				{
					(enumerator7 as IDisposable).Dispose();
				}
				IL_7AB:
				goto IL_9B5;
				IL_2A7:
				num2 = 41;
				goto IL_2AA;
				IL_7B0:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_976:
				goto IL_9AA;
				IL_978:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_988:;
			}
			catch when (endfilter(obj7 is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj8;
				goto IL_978;
			}
			IL_9AA:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_9B5:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x000BE270 File Offset: 0x000BC470
		private void <<EMPTY_NAME>>(object A_0, AsyncCompletedEventArgs A_1)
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
				PictureViewer.oO000oOO oO000oOO = (PictureViewer.oO000oOO)this.Box.Tag;
				IL_1A:
				num2 = 3;
				if (oO000oOO.FindForm() == null)
				{
					goto IL_1A9;
				}
				IL_27:
				num2 = 4;
				if (A_1.Error != null || A_1.Cancelled)
				{
					goto IL_C6;
				}
				IL_3F:
				num2 = 5;
				oO000oOO.Controls.Clear();
				IL_4C:
				num2 = 6;
				oO000oOO.Image = null;
				IL_55:
				num2 = 7;
				oO000oOO.SizeMode = PictureBoxSizeMode.Zoom;
				IL_5E:
				num2 = 8;
				this.O__.Oo00O.(this.Box.Image, (PictureViewer.oO000oOO)this.Box.Tag);
				IL_81:
				num2 = 9;
				oO000oOO.set_Canceled(false);
				IL_8B:
				num2 = 10;
				oO000oOO.set_Completed(true);
				IL_95:
				num2 = 11;
				oO000oOO.set_DownLoadState(PictureViewer.O__o.DownLoaded);
				IL_9F:
				num2 = 12;
				this.Box.Image.Dispose();
				IL_B2:
				num2 = 13;
				this.Box.Image = null;
				goto IL_15C;
				IL_C6:
				num2 = 15;
				oO000oOO.set_Canceled(true);
				IL_D0:
				num2 = 16;
				oO000oOO.set_Completed(false);
				IL_DA:
				num2 = 17;
				if (this.FTPclient != null)
				{
					goto IL_F6;
				}
				IL_E5:
				num2 = 18;
				oO000oOO.Image = oO000oOO.ErrorImage;
				goto IL_15C;
				IL_F6:
				num2 = 20;
				oO000oOO.Image = null;
				IL_100:
				num2 = 21;
				PictureViewer.O0_0_OoOOo o0_0_OoOOo = new PictureViewer.O0_0_OoOOo(this);
				IL_10B:
				num2 = 22;
				o0_0_OoOOo.Dock = DockStyle.Fill;
				IL_116:
				num2 = 23;
				o0_0_OoOOo.AutoSize = false;
				IL_121:
				num2 = 24;
				o0_0_OoOOo.TextAlign = ContentAlignment.MiddleCenter;
				IL_12D:
				num2 = 25;
				o0_0_OoOOo.Text = OO_00oOO.FileSys.GetName(oO000oOO.Tag.ToString());
				IL_14C:
				num2 = 26;
				oO000oOO.Controls.Add(o0_0_OoOOo);
				IL_15C:
				num2 = 27;
				if (!this.o._OoO__0O__. && this.C1PictureBox1.Tag != this.Box.Tag)
				{
					goto IL_1FB;
				}
				IL_17F:
				num2 = 28;
				this.o00o_O0_.O00.((PictureViewer.oO000oOO)this.Box.Tag, new EventArgs());
				IL_19D:
				num2 = 29;
				this.o._OoO__0O__. = false;
				goto IL_1FB;
				IL_1A9:
				num2 = 31;
				if (!((oO000oOO.get_Completed() && oO000oOO.Image != null && oO000oOO.Image != O00O0_oo_.oO_0_O.0OoOo.()) & oO000oOO.Image != oO000oOO.ErrorImage))
				{
					goto IL_1FB;
				}
				IL_1E3:
				num2 = 32;
				oO000oOO.Image.Dispose();
				IL_1F1:
				num2 = 33;
				oO000oOO.Image = null;
				IL_1FB:
				oO000oOO = null;
				IL_1FD:
				num2 = 35;
				this.oo.oo0o0. = false;
				IL_207:
				goto IL_2E9;
				IL_20C:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_2AA:
				goto IL_2DE;
				IL_2AC:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2BC:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_2AC;
			}
			IL_2DE:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2E9:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x000BE58C File Offset: 0x000BC78C
		private void <<EMPTY_NAME>>(string A_0)
		{
			string caption = A_0;
			if (Operators.CompareString(this.DataColumn.DefaultFolder, "", true) > 0)
			{
				A_0 = this.DataColumn.DefaultFolder.TrimEnd(new char[]
				{
					'\\'
				}) + "\\" + A_0;
			}
			A_0 = O0_0_O__.oo_0._0.(A_0);
			PictureViewer.oO000oOO oO000oOO = new PictureViewer.oO000oOO();
			oO000oOO.Tag = A_0;
			Main.O0.oOO00..o0_O._oO00_0O.().SetToolTip(oO000oOO, caption);
			oO000oOO.Size = new Size(56, 56);
			oO000oOO.BorderStyle = BorderStyle.FixedSingle;
			oO000oOO.SizeMode = PictureBoxSizeMode.CenterImage;
			oO000oOO.Click += this.o00o_O0_.O00.;
			oO000oOO.DoubleClick += this.O__.ooOo_.;
			this.FlowLayoutPanel1.Controls.Add(oO000oOO);
			if (Operators.CompareString(A_0, "", true) > 0 && c.oo0o__o00O._.().FileSystem.FileExists(A_0))
			{
				oO000oOO.Image = O00O0_oo_.oO_0_O.0OoOo.();
				return;
			}
			oO000oOO.Image = oO000oOO.ErrorImage;
			oO000oOO.set_Canceled(true);
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x000BE694 File Offset: 0x000BC894
		private void <<EMPTY_NAME>>(string A_0)
		{
			PictureViewer.oO000oOO oO000oOO = new PictureViewer.oO000oOO();
			oO000oOO.Tag = A_0;
			Main.O0.oOO00..o0_O._oO00_0O.().SetToolTip(oO000oOO, OO_00oOO.FileSys.GetName(A_0));
			oO000oOO.Size = new Size(56, 56);
			oO000oOO.BorderStyle = BorderStyle.FixedSingle;
			oO000oOO.SizeMode = PictureBoxSizeMode.CenterImage;
			oO000oOO.Click += this.o00o_O0_.O00.;
			oO000oOO.DoubleClick += this.O__.ooOo_.;
			this.FlowLayoutPanel1.Controls.Add(oO000oOO);
			A_0 = OO_00oOO.ProjectPath + "RemoteFiles\\" + A_0.Replace("/", "\\").Trim(new char[]
			{
				'\\'
			});
			if (OO_00oOO.FileSys.FileExists(A_0))
			{
				oO000oOO.Image = O00O0_oo_.oO_0_O.0OoOo.();
				return;
			}
			PictureViewer.O0_0_OoOOo o0_0_OoOOo = new PictureViewer.O0_0_OoOOo(this);
			o0_0_OoOOo.Dock = DockStyle.Fill;
			o0_0_OoOOo.TextAlign = ContentAlignment.MiddleCenter;
			o0_0_OoOOo.AutoSize = false;
			o0_0_OoOOo.Text = OO_00oOO.FileSys.GetName(A_0);
			oO000oOO.Controls.Add(o0_0_OoOOo);
			oO000oOO.set_Canceled(false);
		}

		// Token: 0x06001DDF RID: 7647 RVA: 0x000BE7A8 File Offset: 0x000BC9A8
		private void <<EMPTY_NAME>>(Image A_0, PictureViewer.oO000oOO A_1)
		{
			Size clientSize = A_1.ClientSize;
			A_1.Image = A_0.GetThumbnailImage(clientSize.Width, clientSize.Height, null, 0);
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x000BE7E0 File Offset: 0x000BC9E0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.C1PictureBox1.Tag = RuntimeHelpers.GetObjectValue(A_0);
			PictureViewer.oO000oOO oO000oOO = (PictureViewer.oO000oOO)A_0;
			if (this.lblMark.Parent != A_0)
			{
				this.lblMark.Top = -2;
				this.lblMark.Left = oO000oOO.Width - this.lblMark.Width + 2;
				oO000oOO.Controls.Add(this.lblMark);
				this.lblMark.Visible = true;
			}
			if (this.C1PictureBox1.Image != null)
			{
				this.C1PictureBox1.Image.Dispose();
				this.C1PictureBox1.Image = null;
			}
			if (oO000oOO.get_Completed())
			{
				this.C1PictureBox1.Visible = true;
				this.C1PictureBox2.Visible = false;
				string text = oO000oOO.Tag.ToString();
				if (this.FTPclient != null)
				{
					text = OO_00oOO.ProjectPath + "RemoteFiles\\" + text.Replace("/", "\\").Trim(new char[]
					{
						'\\'
					});
				}
				if (OO_00oOO.FileSys.FileExists(text))
				{
					this.C1PictureBox1.Image = OO_00oOO.GetImage(text);
				}
			}
			else if (oO000oOO.get_DownLoadState() == PictureViewer.O__o.DownLoading)
			{
				this.C1PictureBox1.Visible = false;
				this.C1PictureBox2.Visible = true;
				this.C1PictureBox2.Image = O00O0_oo_.oO_0_O.0OoOo.();
			}
			else if (oO000oOO.get_Canceled())
			{
				this.C1PictureBox1.Visible = false;
				this.C1PictureBox2.Visible = true;
				this.C1PictureBox2.Image = this.C1PictureBox2.ErrorImage;
			}
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x000BE974 File Offset: 0x000BCB74
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			PictureViewer.oO000oOO oO000oOO = (PictureViewer.oO000oOO)A_0;
			if (this.FTPclient != null)
			{
				if (oO000oOO.get_Completed() && Control.ModifierKeys == Keys.None)
				{
					this.O_oooO_._000.(this.Open, new EventArgs());
				}
				else
				{
					string text = oO000oOO.Tag.ToString();
					string a_ = OO_00oOO.ProjectPath + "RemoteFiles\\" + text.Replace("/", "\\").Trim(new char[]
					{
						'\\'
					});
					if (O00O0_oo_.o0_.0..Contains(text.ToLower()))
					{
						oO000oOO.set_DownLoadState(PictureViewer.O__o.DownLoadByOther);
						MessageBox.Show("其它进程正在下载此文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					oO000oOO.set_DownLoadState(PictureViewer.O__o.Waiting);
					oO000oOO.set_Redownload(true);
					if (!this.AutoDownLoad)
					{
						O\u3002O\u3002 o_u3002O_u = new O\u3002O\u3002(this.FTPclient, text, a_);
						oO000oOO.set_DownLoadState(PictureViewer.O__o.DownLoading);
						O00O0_oo_.o0_.0..Add(text.ToLower());
						if (o_u3002O_u.ShowDialog() == DialogResult.OK)
						{
							oO000oOO.set_DownLoadState(PictureViewer.O__o.DownLoaded);
							oO000oOO.set_Completed(false);
							oO000oOO.set_Canceled(false);
						}
						else
						{
							oO000oOO.set_DownLoadState(PictureViewer.O__o.Canceled);
							oO000oOO.set_Completed(false);
							oO000oOO.set_Canceled(true);
						}
						o_u3002O_u.Dispose();
					}
				}
			}
			else
			{
				this.O_oooO_._000.(this.Open, new EventArgs());
			}
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x000BEAAC File Offset: 0x000BCCAC
		private void <<EMPTY_NAME>>()
		{
			if (this.C1PictureBox1.Image != null && this.C1PictureBox1.Dock != DockStyle.Fill)
			{
				int x = Math.Max(0, (int)Math.Round((double)(this.Panel2.ClientSize.Width - this.C1PictureBox1.Size.Width) / 2.0));
				int y = Math.Max(0, (int)Math.Round((double)(this.Panel2.ClientSize.Height - this.C1PictureBox1.Size.Height) / 2.0));
				this.C1PictureBox1.Location = new Point(x, y);
			}
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x000BEB6C File Offset: 0x000BCD6C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O___Oo_Oo.o0.())
			{
				string a_;
				if (Operators.CompareString(this.DataColumn.FileFilter, "", true) == 0)
				{
					a_ = O00O0_oo_.oo0Oo.0___oOoO.();
				}
				else
				{
					a_ = this.DataColumn.FileFilter;
				}
				List<string> list = OooOOoOOo.Oo._oOo0Oo__oo.(this.Table.Current.DataRow, this.DataColumn, this.FTPclient, a_);
				if (list != null && list.Count > 0)
				{
					try
					{
						foreach (string text in list)
						{
							if (Operators.CompareString(text, "", true) > 0 && !this.O___Oo_Oo.o0.(text))
							{
								break;
							}
						}
					}
					finally
					{
						List<string>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					this.PictureSplitContainer.Panel2Collapsed = (this.OO0.o0o..Count <= 1);
				}
			}
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x000BEC50 File Offset: 0x000BCE50
		internal bool <<EMPTY_NAME>>(string A_0)
		{
			string[] array = new string[]
			{
				"ico",
				"bmp",
				"gif",
				"jpg",
				"png",
				"tif",
				"wmf"
			};
			string text = Path.GetExtension(A_0).Substring(1);
			bool result;
			if (Array.IndexOf<string>(array, text.ToLower()) < 0 && MessageBox.Show("\"" + OO_00oOO.FileSys.GetName(A_0) + "\"并非图片浏览器所支持的文件格式，是否确定要增加？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
			{
				result = false;
			}
			else
			{
				string o_0_.0O0O0O_00. = this.O_0_.0O0O0O_00.;
				int maxLength = this.DataColumn.BaseColumn.MaxLength;
				if (Operators.CompareString(this.O_0_.0O0O0O_00., "", true) > 0)
				{
					this.O_0_.0O0O0O_00. += "\r\n";
				}
				this.O_0_.0O0O0O_00. += A_0;
				if (this.O_0_.0O0O0O_00..Length > maxLength && maxLength > -1)
				{
					this.O_0_.0O0O0O_00. = o_0_.0O0O0O_00.;
					MessageBox.Show("文件路径长度超过当前列允许输入的最大长度；请在菜单中，执行\"更改列\"命令，调整列的长度属性，或将列类型改为备注型。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = false;
				}
				else
				{
					this.o.o0__0.++;
					this.OO0.o0o..Add(A_0);
					this.bd.WriteValue();
					if (this.FTPclient == null)
					{
						this.O000.OO0_o_0_.(A_0);
					}
					else
					{
						this.o_oO0.0o0_0.(A_0);
					}
					this.o._OoO__0O__. = true;
					this.PictureSplitContainer.Panel2Collapsed = (this.OO0.o0o..Count <= 1);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001DE5 RID: 7653 RVA: 0x000BEDD0 File Offset: 0x000BCFD0
		internal string SelectedItem
		{
			get
			{
				string result;
				if (this.C1PictureBox1.Tag == null)
				{
					result = null;
				}
				else
				{
					result = ((Control)this.C1PictureBox1.Tag).Tag.ToString();
				}
				return result;
			}
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x000BEE0C File Offset: 0x000BD00C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O___Oo_Oo.o0.() && this.C1PictureBox1.Tag != null)
			{
				PictureViewer.oO000oOO oO000oOO = (PictureViewer.oO000oOO)this.C1PictureBox1.Tag;
				this.OO0o._00o_oOOo.(oO000oOO.Tag.ToString());
			}
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x000BEE50 File Offset: 0x000BD050
		internal void <<EMPTY_NAME>>(string A_0)
		{
			PictureViewer.oO000oOO oO000oOO = null;
			try
			{
				foreach (object obj in this.FlowLayoutPanel1.Controls)
				{
					PictureViewer.oO000oOO oO000oOO2 = (PictureViewer.oO000oOO)obj;
					if (Operators.CompareString(oO000oOO2.Tag.ToString(), A_0, true) == 0)
					{
						oO000oOO = oO000oOO2;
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
			if (oO000oOO != null)
			{
				int num = this.FlowLayoutPanel1.Controls.IndexOf(oO000oOO);
				string text = "";
				if (num >= 0)
				{
					DataRow dataRow = this.Table.Current.DataRow;
					DataCol a_ = this.DataColumn;
					if (OooOOoOOo.oooOoo.Oo.(dataRow, a_, A_0))
					{
						this.FlowLayoutPanel1.Controls.Remove(oO000oOO);
						this.OO0.o0o..Remove(this.OO0.o0o.[num]);
						int num2 = this.OO0.o0o..Count - 1;
						for (int i = 0; i <= num2; i++)
						{
							if (i > 0)
							{
								text += "\r\n";
							}
							text += this.OO0.o0o.[i];
						}
						this.O_0_.0O0O0O_00. = text;
						this.bd.WriteValue();
						if (this.FlowLayoutPanel1.Controls.Count == 0)
						{
							this.C1PictureBox1.Image = null;
							this.C1PictureBox1.Tag = null;
						}
						else
						{
							if (this.FlowLayoutPanel1.Controls.Count - 1 < num)
							{
								num = this.FlowLayoutPanel1.Controls.Count - 1;
							}
							oO000oOO = (PictureViewer.oO000oOO)this.FlowLayoutPanel1.Controls[num];
							if (oO000oOO.get_Completed())
							{
								this.o00o_O0_.O00.(oO000oOO, new EventArgs());
							}
						}
						this.PictureSplitContainer.Panel2Collapsed = (this.OO0.o0o..Count <= 1);
					}
				}
			}
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x000BF030 File Offset: 0x000BD230
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O___Oo_Oo.o0.())
			{
				DataRow dataRow = this.Table.Current.DataRow;
				DataCol a_ = this.DataColumn;
				while (this.OO0.o0o..Count > 0)
				{
					string a_2 = this.OO0.o0o.[0];
					if (!OooOOoOOo.oooOoo.Oo.(dataRow, a_, a_2))
					{
						break;
					}
					this.OO0.o0o..RemoveAt(0);
				}
				if (this.OO0.o0o..Count == 0)
				{
					this.C1PictureBox1.Image = null;
					this.C1PictureBox1.Tag = null;
					this.FlowLayoutPanel1.Controls.Clear();
					this.O_0_.0O0O0O_00. = "";
					this.bd.WriteValue();
				}
				else
				{
					string text = "";
					int num = this.OO0.o0o..Count - 1;
					for (int i = 0; i <= num; i++)
					{
						if (i > 0)
						{
							text += "\r\n";
						}
						text += this.OO0.o0o.[i];
					}
					this.ImageFiles = text;
				}
				this.PictureSplitContainer.Panel2Collapsed = (this.OO0.o0o..Count <= 1);
			}
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x000BF150 File Offset: 0x000BD350
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Open.Enabled && this.C1PictureBox1.Tag != null)
			{
				DataRow dataRow = this.Table.Current.DataRow;
				DataCol a_ = this.DataColumn;
				PictureViewer.oO000oOO oO000oOO = (PictureViewer.oO000oOO)this.C1PictureBox1.Tag;
				string a_2 = oO000oOO.Tag.ToString();
				if (oO000oOO.get_Completed() || !this.AutoDownLoad)
				{
					if (this.AutoDownLoad && this.AutoUpdate)
					{
						OooOOoOOo.o__o0__O_0O.0_.(dataRow, a_, this.FTPclient, a_2, false);
						return;
					}
					OooOOoOOo.o__o0__O_0O.0_.(dataRow, a_, this.FTPclient, a_2, this.AutoUpdate);
					return;
				}
				else
				{
					if (this.FTPclient != null)
					{
						MessageBox.Show("此文件未下载完成，无法打开！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					MessageBox.Show("此文件不存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x000BF228 File Offset: 0x000BD428
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			BindingManagerBase bindingManagerBase = base.DataBindings[0].BindingManagerBase;
			if (bindingManagerBase.Position >= 1)
			{
				bindingManagerBase.Position--;
			}
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x000BF260 File Offset: 0x000BD460
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			BindingManagerBase bindingManagerBase = base.DataBindings[0].BindingManagerBase;
			if (bindingManagerBase.Position < bindingManagerBase.Count - 1)
			{
				bindingManagerBase.Position++;
			}
		}

		// Token: 0x06001DEC RID: 7660 RVA: 0x000BF2A0 File Offset: 0x000BD4A0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count != 0)
			{
				o\u3002\u3002 o_u3002_u = new o\u3002\u3002();
				PictureViewer pictureViewer = o_u3002_u.ooo_O.o_0OO00.();
				pictureViewer.FTPclient = this.FTPclient;
				pictureViewer.Add.Enabled = this.Add.Enabled;
				pictureViewer.Delete.Enabled = this.Delete.Enabled;
				pictureViewer.Clear.Enabled = this.Clear.Enabled;
				pictureViewer.Open.Enabled = this.Open.Enabled;
				pictureViewer.SaveAs.Enabled = this.SaveAs.Enabled;
				pictureViewer.Manager.Enabled = this.Manager.Enabled;
				pictureViewer.lblConnect.Enabled = this.lblConnect.Enabled;
				pictureViewer.lblUpdate.Enabled = this.lblUpdate.Enabled;
				pictureViewer.Add.Visible = this.Add.Visible;
				pictureViewer.Delete.Visible = this.Delete.Visible;
				pictureViewer.Clear.Visible = this.Clear.Visible;
				pictureViewer.Open.Visible = this.Open.Visible;
				pictureViewer.SaveAs.Visible = this.SaveAs.Visible;
				pictureViewer.Manager.Visible = this.Manager.Visible;
				pictureViewer.lblConnect.Visible = this.lblConnect.Visible;
				pictureViewer.lblUpdate.Visible = this.lblUpdate.Visible;
				pictureViewer.AutoUpdate = this.AutoUpdate;
				pictureViewer.AutoDownLoad = false;
				base.DataBindings[0].WriteValue();
				o_u3002_u.ooo_O.o_0OO00.().DataBindings.Add("ImageFiles", RuntimeHelpers.GetObjectValue(base.DataBindings[0].DataSource), base.DataBindings[0].BindingMemberInfo.BindingMember);
				o_u3002_u.ShowDialog();
				o_u3002_u.Dispose();
				base.DataBindings[0].ReadValue();
			}
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x000BF4BC File Offset: 0x000BD6BC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.Parent != null)
			{
				if (this.FTPclient == null)
				{
					this.lblConnect.Visible = false;
					this.lblUpdate.Visible = false;
				}
				else if (!this.AutoDownLoad)
				{
					this.lblUpdate.Visible = false;
				}
				Application.Idle += this.O_.0O_0_o_.;
				NetworkChange.NetworkAvailabilityChanged += this.o.0O_o.;
				NetworkChange.NetworkAddressChanged += this.o0Oo.oo0oo000.;
				return;
			}
			Application.Idle -= this.O_.0O_0_o_.;
			NetworkChange.NetworkAvailabilityChanged -= this.o.0O_o.;
			NetworkChange.NetworkAddressChanged -= this.o0Oo.oo0oo000.;
			if (this.FTPclient != null)
			{
				if (this.FTPclient.Connected)
				{
					this.FTPclient.Close();
				}
				this.FTPclient = null;
				if (Operators.CompareString(this.o0OO_._OO., "", true) > 0 && O00O0_oo_.o0_.0..Contains(this.o0OO_._OO..ToLower()))
				{
					O00O0_oo_.o0_.0..Remove(this.o0OO_._OO..ToLower());
				}
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x000BF5D8 File Offset: 0x000BD7D8
		internal DataCol DataColumn
		{
			get
			{
				DataTable dataTable = ((OOOoO__0_o0)this.bd.DataSource).oo_Oo_Oo._oo.();
				return OO_00oOO.DataTables[dataTable.TableName].DataCols[this.bd.BindingMemberInfo.BindingField];
			}
		}

		// Token: 0x06001DEF RID: 7663 RVA: 0x000BF628 File Offset: 0x000BD828
		private bool <<EMPTY_NAME>>()
		{
			bool result;
			if (this.bm == null)
			{
				result = false;
			}
			else if (this.bm.Position >= 0)
			{
				switch (this.ReadOnly)
				{
				case BooleanEnum.Default:
					if (!this.Table.AllowEdit)
					{
						result = false;
					}
					else
					{
						DataRow row = ((DataRowView)this.bm.Current).Row;
						string bindingField = base.DataBindings[0].BindingMemberInfo.BindingField;
						bool allowEdit;
						if (this.Table.Cols.Contains(bindingField))
						{
							allowEdit = this.Table.Cols[bindingField].AllowEdit;
						}
						else
						{
							allowEdit = this.Table.DataTable.DataCols[bindingField].AllowEdit;
						}
						result = ((row.IsNull("_Locked") || !Conversions.ToBoolean(row["_Locked"])) && allowEdit);
					}
					break;
				case BooleanEnum.True:
					result = false;
					break;
				case BooleanEnum.False:
					result = true;
					break;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001DF0 RID: 7664 RVA: 0x000BF740 File Offset: 0x000BD940
		private void <<EMPTY_NAME>>(object A_0, ConvertEventArgs A_1)
		{
			DataRowView dataRowView = (DataRowView)this.bd.BindingManagerBase.Current;
			string bindingField = this.bd.BindingMemberInfo.BindingField;
			if (Operators.CompareString(A_1.Value.ToString(), dataRowView[bindingField].ToString(), true) != 0)
			{
				this.Table.O00O00oO.Oo0..oOoo0oOOo_._Oo.(new Oo_0OoOoO(this.Table, dataRowView.Row, bindingField));
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001DF1 RID: 7665 RVA: 0x000BF7B8 File Offset: 0x000BD9B8
		private Table Table
		{
			get
			{
				Table result;
				if (base.DataBindings.Count > 0)
				{
					if (((OOOoO__0_o0)this.bd.DataSource).oo_Oo_Oo._oo.().DataSet == O00O0_oo_.o0._OO.())
					{
						result = OO_00oOO.Tables[((OOOoO__0_o0)this.bd.DataSource).oo0O.oo_O0__O.()];
					}
					else
					{
						result = null;
					}
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x000BF81D File Offset: 0x000BDA1D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.a == null)
			{
				this.a = this.FTPclient.o_O0oo.O___0.();
			}
			this.a.OpenManager();
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x000BF843 File Offset: 0x000BDA43
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (A_1.Button == MouseButtons.Left)
			{
				this.OO0.o0o. = A_1.X;
				this.o_Oo._o0_00o00. = A_1.Y;
				this.OO0.o0o. = true;
				this.C1PictureBox1.Cursor = Cursors.Hand;
			}
		}

		// Token: 0x06001DF4 RID: 7668 RVA: 0x000BF884 File Offset: 0x000BDA84
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			int num = this.Panel2.HorizontalScroll.Value - (A_1.X - this.OO0.o0o.);
			int num2 = this.Panel2.VerticalScroll.Value - (A_1.Y - this.o_Oo._o0_00o00.);
			if (this.OO0.o0o.)
			{
				if (!(num >= 0 & num <= this.Panel2.HorizontalScroll.Maximum))
				{
					num = this.Panel2.HorizontalScroll.Value;
				}
				if (!(num2 >= 0 & num2 <= this.Panel2.VerticalScroll.Maximum))
				{
					num2 = this.Panel2.VerticalScroll.Value;
				}
				this.Panel2.AutoScrollPosition = new Point(num, num2);
			}
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x000BF94B File Offset: 0x000BDB4B
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			this.OO0.o0o. = false;
			this.C1PictureBox1.Cursor = Cursors.Default;
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x000BF964 File Offset: 0x000BDB64
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.SizeMode == PictureBoxSizeMode.Zoom)
			{
				this.SizeMode = PictureBoxSizeMode.AutoSize;
				return;
			}
			this.SizeMode = PictureBoxSizeMode.Zoom;
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x000BF980 File Offset: 0x000BDB80
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.C1PictureBox1.Tag != null)
			{
				string text = ((Control)this.C1PictureBox1.Tag).Tag.ToString();
				if (this.FTPclient != null)
				{
					text = OO_00oOO.ProjectPath + "RemoteFiles\\" + text.Replace("/", "\\").Trim(new char[]
					{
						'\\'
					});
				}
				if (c.oo0o__o00O._.().FileSystem.FileExists(text))
				{
					try
					{
						SaveFileDialog saveFileDialog = new SaveFileDialog();
						saveFileDialog.FileName = OO_00oOO.FileSys.GetName(text);
						saveFileDialog.Filter = Path.GetExtension(text).Trim(new char[]
						{
							'.'
						}) + "|*" + Path.GetExtension(text);
						if (saveFileDialog.ShowDialog() == DialogResult.OK)
						{
							OO_00oOO.FileSys.CopyFile(text, saveFileDialog.FileName, true);
						}
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
					}
				}
			}
		}

		// Token: 0x06001DF8 RID: 7672 RVA: 0x000BFA8C File Offset: 0x000BDC8C
		private void <<EMPTY_NAME>>(object A_0, NetworkAvailabilityEventArgs A_1)
		{
			if (this.FTPclient != null)
			{
				this.oO._00_o0oooo. = true;
				this.FTPclient.Connected = false;
				this.OO0.o0o. = DateTime.Now;
			}
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x000BFAB4 File Offset: 0x000BDCB4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.FTPclient != null)
			{
				this.oO._00_o0oooo. = true;
				this.FTPclient.Connected = false;
				this.OO0.o0o. = DateTime.Now;
			}
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x000BFADC File Offset: 0x000BDCDC
		private void <<EMPTY_NAME>>(string A_0)
		{
			if (O00O0_oo_.o0_.0..Contains(A_0.ToLower()))
			{
				O00O0_oo_.o0_.0..Remove(A_0.ToLower());
			}
			if (this.AutoDownLoad)
			{
				this.O._oo0oooO_. = false;
				try
				{
					foreach (object obj in this.FlowLayoutPanel1.Controls)
					{
						PictureViewer.oO000oOO oO000oOO = (PictureViewer.oO000oOO)obj;
						if (Operators.CompareString(oO000oOO.Tag.ToString(), A_0, true) == 0)
						{
							oO000oOO.set_DownLoadState(PictureViewer.O__o.DownLoaded);
							oO000oOO.set_Canceled(false);
							oO000oOO.set_Completed(false);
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
		}

		// Token: 0x06001DFB RID: 7675 RVA: 0x000BFB94 File Offset: 0x000BDD94
		private void <<EMPTY_NAME>>(string A_0, bool A_1)
		{
			if (O00O0_oo_.o0_.0..Contains(A_0.ToLower()))
			{
				O00O0_oo_.o0_.0..Remove(A_0.ToLower());
			}
			if (this.AutoDownLoad)
			{
				this.O._oo0oooO_. = false;
				try
				{
					foreach (object obj in this.FlowLayoutPanel1.Controls)
					{
						PictureViewer.oO000oOO oO000oOO = (PictureViewer.oO000oOO)obj;
						if (Operators.CompareString(oO000oOO.Tag.ToString(), A_0, true) == 0)
						{
							oO000oOO.set_Canceled(true);
							oO000oOO.set_Completed(false);
							if (A_1)
							{
								oO000oOO.set_DownLoadState(PictureViewer.O__o.Waiting);
							}
							else
							{
								oO000oOO.set_DownLoadState(PictureViewer.O__o.Canceled);
							}
							if (base.FindForm() != null && !OO_00oOO.BaseMainForm.IsDisposed && !this.FTPclient.oO0O._0OOO0_O. && OO_00oOO.BaseMainForm.IsHandleCreated)
							{
								OO_00oOO.BaseMainForm.Invoke(new PictureViewer.o_Ooo0O(this.O___Oo_Oo.o0.), new object[]
								{
									oO000oOO,
									A_0
								});
								break;
							}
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
		}

		// Token: 0x06001DFC RID: 7676 RVA: 0x000BFCB4 File Offset: 0x000BDEB4
		private void <<EMPTY_NAME>>(string A_0, string A_1, bool A_2)
		{
			this.O._oo0oooO_. = false;
			if (!A_2)
			{
				try
				{
					foreach (object obj in this.FlowLayoutPanel1.Controls)
					{
						PictureViewer.oO000oOO oO000oOO = (PictureViewer.oO000oOO)obj;
						if (Operators.CompareString(oO000oOO.Tag.ToString(), A_0, true) == 0)
						{
							oO000oOO.set_DownLoadState(PictureViewer.O__o.Waiting);
							oO000oOO.set_Redownload(true);
							oO000oOO.set_Canceled(false);
							oO000oOO.set_Completed(true);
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
		}

		// Token: 0x06001DFD RID: 7677 RVA: 0x000BFD4C File Offset: 0x000BDF4C
		private void <<EMPTY_NAME>>()
		{
			this.O._oo0oooO_. = false;
			this.oO._00_o0oooo. = false;
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x000BFD5C File Offset: 0x000BDF5C
		private void <<EMPTY_NAME>>(PictureViewer.oO000oOO A_0, string A_1)
		{
			PictureViewer.O0_0_OoOOo o0_0_OoOOo = new PictureViewer.O0_0_OoOOo(this);
			o0_0_OoOOo.Dock = DockStyle.Fill;
			o0_0_OoOOo.TextAlign = ContentAlignment.MiddleCenter;
			o0_0_OoOOo.AutoSize = false;
			o0_0_OoOOo.Text = OO_00oOO.FileSys.GetName(A_1);
			A_0.Controls.Add(o0_0_OoOOo);
			if (this.C1PictureBox2.Visible)
			{
				this.C1PictureBox2.Visible = true;
				this.C1PictureBox1.Visible = false;
				this.C1PictureBox2.Image = this.C1PictureBox2.ErrorImage;
				if (this.C1PictureBox1.Tag == null)
				{
					this.o00o_O0_.O00.(A_0, new EventArgs());
				}
			}
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x000BFDF8 File Offset: 0x000BDFF8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.FTPclient != null && !this.FTPclient.Connected && this.oO._00_o0oooo. && (DateTime.Now - this.OO0.o0o.).TotalSeconds > 3.0 && NetworkInterface.GetIsNetworkAvailable())
			{
				if (this.FTPclient.Connect())
				{
					this.oO._00_o0oooo. = false;
					return;
				}
				this.OO0.o0o. = DateTime.Now.AddSeconds(8.0);
			}
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x000BFE80 File Offset: 0x000BE080
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.FTPclient.Connected = false;
			this.FTPclient.Connect();
			if (this.FTPclient.Connected)
			{
				MessageBox.Show("已经重新连接FTP服务器!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			MessageBox.Show("重新连接FTP服务器失败!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x000BFEDC File Offset: 0x000BE0DC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				foreach (object obj in this.FlowLayoutPanel1.Controls)
				{
					PictureViewer.oO000oOO oO000oOO = (PictureViewer.oO000oOO)obj;
					if (oO000oOO.get_DownLoadState() == PictureViewer.O__o.Waiting || oO000oOO.get_DownLoadState() == PictureViewer.O__o.DownLoaded)
					{
						string text = oO000oOO.Tag.ToString();
						string file = OO_00oOO.ProjectPath + "RemoteFiles\\" + text.Replace("/", "\\").Trim(new char[]
						{
							'\\'
						});
						if (OO_00oOO.FileSys.FileExists(file))
						{
							OO_00oOO.FileSys.DeleteFile(file);
						}
						oO000oOO.set_DownLoadState(PictureViewer.O__o.Waiting);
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

		// Token: 0x06001E02 RID: 7682 RVA: 0x000BFFA4 File Offset: 0x000BE1A4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.C1PictureBox1.Tag != null)
			{
				this.O__.ooOo_.(RuntimeHelpers.GetObjectValue(this.C1PictureBox1.Tag), A_1);
			}
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x000BFFCA File Offset: 0x000BE1CA
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.lblMark.ForeColor = Color.Red;
		}

		// Token: 0x04000C6F RID: 3183
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000C70 RID: 3184
		[AccessedThroughProperty("Panel2")]
		[CompilerGenerated]
		private Panel <<EMPTY_NAME>>;

		// Token: 0x04000C71 RID: 3185
		[AccessedThroughProperty("PrevRecord")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C72 RID: 3186
		[CompilerGenerated]
		[AccessedThroughProperty("NextRecord")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C73 RID: 3187
		[CompilerGenerated]
		[AccessedThroughProperty("Add")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C74 RID: 3188
		[AccessedThroughProperty("Delete")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C75 RID: 3189
		[AccessedThroughProperty("Open")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C76 RID: 3190
		[CompilerGenerated]
		[AccessedThroughProperty("PictureSplitContainer")]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x04000C77 RID: 3191
		[CompilerGenerated]
		[AccessedThroughProperty("FlowLayoutPanel1")]
		private FlowLayoutPanel <<EMPTY_NAME>>;

		// Token: 0x04000C78 RID: 3192
		[AccessedThroughProperty("C1PictureBox1")]
		[CompilerGenerated]
		private C1PictureBox <<EMPTY_NAME>>;

		// Token: 0x04000C79 RID: 3193
		[AccessedThroughProperty("Clear")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C7A RID: 3194
		[AccessedThroughProperty("Full")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C7B RID: 3195
		[AccessedThroughProperty("SplitContainer")]
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x04000C7C RID: 3196
		[AccessedThroughProperty("Manager")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C7D RID: 3197
		[AccessedThroughProperty("Stretch")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C7E RID: 3198
		[CompilerGenerated]
		[AccessedThroughProperty("FlowLayoutPanel2")]
		private FlowLayoutPanel <<EMPTY_NAME>>;

		// Token: 0x04000C7F RID: 3199
		[AccessedThroughProperty("SaveAs")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C80 RID: 3200
		[CompilerGenerated]
		[AccessedThroughProperty("Timer1")]
		private System.Windows.Forms.Timer <<EMPTY_NAME>>;

		// Token: 0x04000C81 RID: 3201
		[CompilerGenerated]
		[AccessedThroughProperty("lblConnect")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C82 RID: 3202
		[CompilerGenerated]
		[AccessedThroughProperty("lblUpdate")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C83 RID: 3203
		[AccessedThroughProperty("C1PictureBox2")]
		[CompilerGenerated]
		private C1PictureBox <<EMPTY_NAME>>;

		// Token: 0x04000C84 RID: 3204
		[CompilerGenerated]
		[AccessedThroughProperty("Label1")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C85 RID: 3205
		[CompilerGenerated]
		[AccessedThroughProperty("lblMark")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C86 RID: 3206
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000C87 RID: 3207
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000C88 RID: 3208
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C89 RID: 3209
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C8A RID: 3210
		private int <<EMPTY_NAME>>;

		// Token: 0x04000C8B RID: 3211
		private int <<EMPTY_NAME>>;

		// Token: 0x04000C8C RID: 3212
		private int <<EMPTY_NAME>>;

		// Token: 0x04000C8D RID: 3213
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C8E RID: 3214
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000C8F RID: 3215
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04000C90 RID: 3216
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C91 RID: 3217
		[AccessedThroughProperty("_FTPClient")]
		[CompilerGenerated]
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04000C92 RID: 3218
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C93 RID: 3219
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C94 RID: 3220
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C95 RID: 3221
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C96 RID: 3222
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C97 RID: 3223
		[AccessedThroughProperty("bdm")]
		[CompilerGenerated]
		private Binding <<EMPTY_NAME>>;

		// Token: 0x04000C98 RID: 3224
		[CompilerGenerated]
		[AccessedThroughProperty("Box")]
		private PictureBox <<EMPTY_NAME>>;

		// Token: 0x04000C99 RID: 3225
		[CompilerGenerated]
		private PictureViewer.oOoO <<EMPTY_NAME>>;

		// Token: 0x04000C9A RID: 3226
		private FTPClient a;

		// Token: 0x0200026E RID: 622
		// (Invoke) Token: 0x06001E07 RID: 7687
		public delegate void oOoO(object A_0, EventArgs A_1);

		// Token: 0x0200026F RID: 623
		internal class oO000oOO : PictureBox
		{
			// Token: 0x06001E09 RID: 7689 RVA: 0x000BFFE4 File Offset: 0x000BE1E4
			internal bool get_Completed()
			{
				return this._Completed;
			}

			// Token: 0x06001E0A RID: 7690 RVA: 0x000BFFEC File Offset: 0x000BE1EC
			internal void set_Completed(bool value)
			{
				this._Completed = value;
			}

			// Token: 0x06001E0B RID: 7691 RVA: 0x000BFFF5 File Offset: 0x000BE1F5
			internal bool get_Canceled()
			{
				return this._Canceled;
			}

			// Token: 0x06001E0C RID: 7692 RVA: 0x000BFFFD File Offset: 0x000BE1FD
			internal void set_Canceled(bool value)
			{
				this._Canceled = value;
			}

			// Token: 0x06001E0D RID: 7693 RVA: 0x000C0006 File Offset: 0x000BE206
			public PictureViewer.O__o get_DownLoadState()
			{
				return this._DownLoadState;
			}

			// Token: 0x06001E0E RID: 7694 RVA: 0x000C000E File Offset: 0x000BE20E
			public void set_DownLoadState(PictureViewer.O__o value)
			{
				this._DownLoadState = value;
				if (value == PictureViewer.O__o.DownLoading)
				{
					this.set_Compared(true);
					this.set_Redownload(false);
				}
			}

			// Token: 0x06001E0F RID: 7695 RVA: 0x000C0029 File Offset: 0x000BE229
			public bool get_Compared()
			{
				return this._Compared;
			}

			// Token: 0x06001E10 RID: 7696 RVA: 0x000C0031 File Offset: 0x000BE231
			public void set_Compared(bool value)
			{
				this._Compared = value;
			}

			// Token: 0x06001E11 RID: 7697 RVA: 0x000C003A File Offset: 0x000BE23A
			internal bool get_Redownload()
			{
				return this._Redownload;
			}

			// Token: 0x06001E12 RID: 7698 RVA: 0x000C0042 File Offset: 0x000BE242
			internal void set_Redownload(bool value)
			{
				this._Redownload = value;
			}

			// Token: 0x04000C9B RID: 3227
			private bool _Completed;

			// Token: 0x04000C9C RID: 3228
			private bool _Canceled;

			// Token: 0x04000C9D RID: 3229
			private bool _Loading;

			// Token: 0x04000C9E RID: 3230
			private PictureViewer.O__o _DownLoadState;

			// Token: 0x04000C9F RID: 3231
			private bool _Compared;

			// Token: 0x04000CA0 RID: 3232
			private bool _Redownload;
		}

		// Token: 0x02000270 RID: 624
		internal class O0_0_OoOOo : Label
		{
			// Token: 0x06001E13 RID: 7699 RVA: 0x000C004C File Offset: 0x000BE24C
			internal O0_0_OoOOo(PictureViewer A_0)
			{
				base.Click += this.MyLabel_Click;
				base.DoubleClick += this.MyLabel_DoubleClick;
				this.piv = A_0;
				Main.O0.oOO00..o0_O._oO00_0O.().SetToolTip(this, "双击下载或更新文件！");
			}

			// Token: 0x06001E14 RID: 7700 RVA: 0x000C009F File Offset: 0x000BE29F
			private void MyLabel_Click(object sender, EventArgs e)
			{
				if (base.Parent != null)
				{
					this.piv.o00o_O0_.O00.(base.Parent, e);
				}
			}

			// Token: 0x06001E15 RID: 7701 RVA: 0x000C00BB File Offset: 0x000BE2BB
			private void MyLabel_DoubleClick(object sender, EventArgs e)
			{
				if (base.Parent != null)
				{
					this.piv.O__.ooOo_.(base.Parent, e);
				}
			}

			// Token: 0x04000CA1 RID: 3233
			private PictureViewer piv;
		}

		// Token: 0x02000271 RID: 625
		internal enum O__o
		{
			// Token: 0x04000CA3 RID: 3235
			Waiting,
			// Token: 0x04000CA4 RID: 3236
			DownLoading,
			// Token: 0x04000CA5 RID: 3237
			DownLoaded,
			// Token: 0x04000CA6 RID: 3238
			Canceled,
			// Token: 0x04000CA7 RID: 3239
			DownLoadByOther
		}

		// Token: 0x02000272 RID: 626
		// (Invoke) Token: 0x06001E19 RID: 7705
		public delegate void o_Ooo0O(PictureViewer.oO000oOO A_0, string A_1);
	}
}
