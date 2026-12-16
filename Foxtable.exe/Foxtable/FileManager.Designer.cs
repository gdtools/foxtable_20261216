using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000276 RID: 630
	[DesignerGenerated]
	internal class FileManager : UserControl
	{
		// Token: 0x06001E91 RID: 7825 RVA: 0x000D1E6A File Offset: 0x000D006A
		public FileManager()
		{
			base.ParentChanged += this.o._0o.;
			this.oO_oo._O00O. = true;
			this.oOO_.OoO0. = true;
			this.O0.O_Ooo00O0. = true;
			this.ooO0.0.();
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x000D1EA0 File Offset: 0x000D00A0
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.oO_oo._O00O. != null)
				{
					this.oO_oo._O00O..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x000D1EE0 File Offset: 0x000D00E0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.ListBox1 = new ListBox();
			this.Clear = new Label();
			this.Open = new Label();
			this.Add = new Label();
			this.Delete = new Label();
			this.SplitContainer1 = new SplitContainer();
			this.FlowLayoutPanel1 = new FlowLayoutPanel();
			this.Folder = new Label();
			this.Manager = new Label();
			this.SaveAs = new Label();
			this.Connect = new Label();
			this.FullView = new Label();
			this.SplitContainer1.Panel1.SuspendLayout();
			this.SplitContainer1.Panel2.SuspendLayout();
			this.SplitContainer1.SuspendLayout();
			this.FlowLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.ListBox1.Dock = DockStyle.Fill;
			this.ListBox1.FormattingEnabled = true;
			this.ListBox1.IntegralHeight = false;
			this.ListBox1.ItemHeight = 12;
			this.ListBox1.Location = new Point(0, 0);
			this.ListBox1.Name = "ListBox1";
			this.ListBox1.Size = new Size(367, 331);
			this.ListBox1.TabIndex = 0;
			this.Clear.AutoSize = true;
			this.Clear.Cursor = Cursors.Hand;
			this.Clear.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.Clear.ForeColor = Color.Blue;
			this.Clear.Location = new Point(120, 2);
			this.Clear.Margin = new Padding(0, 0, 1, 0);
			this.Clear.Name = "Clear";
			this.Clear.Size = new Size(29, 12);
			this.Clear.TabIndex = 6;
			this.Clear.Text = "清除";
			this.Open.AutoSize = true;
			this.Open.Cursor = Cursors.Hand;
			this.Open.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.Open.ForeColor = Color.Blue;
			this.Open.Location = new Point(60, 2);
			this.Open.Margin = new Padding(0, 0, 1, 0);
			this.Open.Name = "Open";
			this.Open.Size = new Size(29, 12);
			this.Open.TabIndex = 4;
			this.Open.Text = "打开";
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
			this.Delete.Location = new Point(90, 2);
			this.Delete.Margin = new Padding(0, 0, 1, 0);
			this.Delete.Name = "Delete";
			this.Delete.Size = new Size(29, 12);
			this.Delete.TabIndex = 0;
			this.Delete.Text = "删除";
			this.SplitContainer1.Dock = DockStyle.Fill;
			this.SplitContainer1.FixedPanel = FixedPanel.Panel2;
			this.SplitContainer1.IsSplitterFixed = true;
			this.SplitContainer1.Location = new Point(0, 0);
			this.SplitContainer1.Name = "SplitContainer1";
			this.SplitContainer1.Orientation = Orientation.Horizontal;
			this.SplitContainer1.Panel1.Controls.Add(this.ListBox1);
			this.SplitContainer1.Panel1MinSize = 15;
			this.SplitContainer1.Panel2.Controls.Add(this.FlowLayoutPanel1);
			this.SplitContainer1.Panel2MinSize = 16;
			this.SplitContainer1.Size = new Size(367, 353);
			this.SplitContainer1.SplitterDistance = 331;
			this.SplitContainer1.TabIndex = 3;
			this.FlowLayoutPanel1.Controls.Add(this.Add);
			this.FlowLayoutPanel1.Controls.Add(this.Folder);
			this.FlowLayoutPanel1.Controls.Add(this.Open);
			this.FlowLayoutPanel1.Controls.Add(this.Delete);
			this.FlowLayoutPanel1.Controls.Add(this.Clear);
			this.FlowLayoutPanel1.Controls.Add(this.Manager);
			this.FlowLayoutPanel1.Controls.Add(this.SaveAs);
			this.FlowLayoutPanel1.Controls.Add(this.Connect);
			this.FlowLayoutPanel1.Controls.Add(this.FullView);
			this.FlowLayoutPanel1.Dock = DockStyle.Fill;
			this.FlowLayoutPanel1.Location = new Point(0, 0);
			this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
			this.FlowLayoutPanel1.Padding = new Padding(0, 2, 0, 0);
			this.FlowLayoutPanel1.Size = new Size(367, 18);
			this.FlowLayoutPanel1.TabIndex = 9;
			this.Folder.AutoSize = true;
			this.Folder.Cursor = Cursors.Hand;
			this.Folder.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.Folder.ForeColor = Color.Blue;
			this.Folder.Location = new Point(30, 2);
			this.Folder.Margin = new Padding(0, 0, 1, 0);
			this.Folder.Name = "Folder";
			this.Folder.Size = new Size(29, 12);
			this.Folder.TabIndex = 10;
			this.Folder.Text = "目录";
			this.Manager.AutoSize = true;
			this.Manager.Cursor = Cursors.Hand;
			this.Manager.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.Manager.ForeColor = Color.Blue;
			this.Manager.Location = new Point(150, 2);
			this.Manager.Margin = new Padding(0, 0, 1, 0);
			this.Manager.Name = "Manager";
			this.Manager.Size = new Size(29, 12);
			this.Manager.TabIndex = 7;
			this.Manager.Text = "管理";
			this.Manager.Visible = false;
			this.SaveAs.AutoSize = true;
			this.SaveAs.Cursor = Cursors.Hand;
			this.SaveAs.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.SaveAs.ForeColor = Color.Blue;
			this.SaveAs.Location = new Point(180, 2);
			this.SaveAs.Margin = new Padding(0, 0, 1, 0);
			this.SaveAs.Name = "SaveAs";
			this.SaveAs.Size = new Size(29, 12);
			this.SaveAs.TabIndex = 9;
			this.SaveAs.Text = "另存";
			this.Connect.AutoSize = true;
			this.Connect.Cursor = Cursors.Hand;
			this.Connect.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.Connect.ForeColor = Color.Blue;
			this.Connect.Location = new Point(210, 2);
			this.Connect.Margin = new Padding(0, 0, 1, 0);
			this.Connect.Name = "Connect";
			this.Connect.Size = new Size(29, 12);
			this.Connect.TabIndex = 11;
			this.Connect.Text = "重连";
			this.FullView.AutoSize = true;
			this.FullView.Cursor = Cursors.Hand;
			this.FullView.Font = new Font("宋体", 9f, FontStyle.Underline, GraphicsUnit.Point, 134);
			this.FullView.ForeColor = Color.Blue;
			this.FullView.Location = new Point(240, 2);
			this.FullView.Margin = new Padding(0, 0, 1, 0);
			this.FullView.Name = "FullView";
			this.FullView.Size = new Size(29, 12);
			this.FullView.TabIndex = 12;
			this.FullView.Text = "看图";
			this.FullView.Visible = false;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.SplitContainer1);
			base.Name = "o..O.00.";
			base.Size = new Size(367, 353);
			this.SplitContainer1.Panel1.ResumeLayout(false);
			this.SplitContainer1.Panel2.ResumeLayout(false);
			this.SplitContainer1.ResumeLayout(false);
			this.FlowLayoutPanel1.ResumeLayout(false);
			this.FlowLayoutPanel1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001E94 RID: 7828 RVA: 0x000D293E File Offset: 0x000D0B3E
		// (set) Token: 0x06001E95 RID: 7829 RVA: 0x000D2948 File Offset: 0x000D0B48
		internal virtual ListBox ListBox1
		{
			[CompilerGenerated]
			get
			{
				return this.ooo0O0_0._.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.OoO___.O.);
				ListBox listBox = this.ooo0O0_0._.;
				if (listBox != null)
				{
					listBox.DoubleClick -= value2;
				}
				this.ooo0O0_0._. = value;
				listBox = this.ooo0O0_0._.;
				if (listBox != null)
				{
					listBox.DoubleClick += value2;
				}
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001E96 RID: 7830 RVA: 0x000D298B File Offset: 0x000D0B8B
		// (set) Token: 0x06001E97 RID: 7831 RVA: 0x000D2994 File Offset: 0x000D0B94
		internal virtual Label Clear
		{
			[CompilerGenerated]
			get
			{
				return this.o00O_0OO._.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.oo0O_oo._o_o.);
				Label label = this.o00O_0OO._.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.o00O_0OO._. = value;
				label = this.o00O_0OO._.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001E98 RID: 7832 RVA: 0x000D29D7 File Offset: 0x000D0BD7
		// (set) Token: 0x06001E99 RID: 7833 RVA: 0x000D29E0 File Offset: 0x000D0BE0
		internal virtual Label Open
		{
			[CompilerGenerated]
			get
			{
				return this.oo0O_0__o.o0__.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.O_.OO_0OoO_o.);
				Label label = this.oo0O_0__o.o0__.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.oo0O_0__o.o0__. = value;
				label = this.oo0O_0__o.o0__.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001E9A RID: 7834 RVA: 0x000D2A23 File Offset: 0x000D0C23
		// (set) Token: 0x06001E9B RID: 7835 RVA: 0x000D2A2C File Offset: 0x000D0C2C
		internal virtual Label Add
		{
			[CompilerGenerated]
			get
			{
				return this.Oo._OOo___.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.O000.0o_O0o.);
				Label oo._OOo___. = this.Oo._OOo___.;
				if (oo._OOo___. != null)
				{
					oo._OOo___..Click -= value2;
				}
				this.Oo._OOo___. = value;
				oo._OOo___. = this.Oo._OOo___.;
				if (oo._OOo___. != null)
				{
					oo._OOo___..Click += value2;
				}
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001E9C RID: 7836 RVA: 0x000D2A6F File Offset: 0x000D0C6F
		// (set) Token: 0x06001E9D RID: 7837 RVA: 0x000D2A78 File Offset: 0x000D0C78
		internal virtual Label Delete
		{
			[CompilerGenerated]
			get
			{
				return this.oo0000._.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ooO0_.OOOO__o.);
				Label label = this.oo0000._.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.oo0000._. = value;
				label = this.oo0000._.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001E9E RID: 7838 RVA: 0x000D2ABB File Offset: 0x000D0CBB
		// (set) Token: 0x06001E9F RID: 7839 RVA: 0x000D2AC3 File Offset: 0x000D0CC3
		internal virtual SplitContainer SplitContainer1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x000D2ACC File Offset: 0x000D0CCC
		// (set) Token: 0x06001EA1 RID: 7841 RVA: 0x000D2AD4 File Offset: 0x000D0CD4
		internal virtual Label Manager
		{
			[CompilerGenerated]
			get
			{
				return this.o_OO0o_._.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Oo.O0o_0o.);
				Label label = this.o_OO0o_._.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.o_OO0o_._. = value;
				label = this.o_OO0o_._.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x000D2B17 File Offset: 0x000D0D17
		// (set) Token: 0x06001EA3 RID: 7843 RVA: 0x000D2B1F File Offset: 0x000D0D1F
		internal virtual FlowLayoutPanel FlowLayoutPanel1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x000D2B28 File Offset: 0x000D0D28
		// (set) Token: 0x06001EA5 RID: 7845 RVA: 0x000D2B30 File Offset: 0x000D0D30
		internal virtual Label SaveAs
		{
			[CompilerGenerated]
			get
			{
				return this.o_0ooO__O.o.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.o_o_0_Oo___.O.);
				Label label = this.o_0ooO__O.o.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.o_0ooO__O.o. = value;
				label = this.o_0ooO__O.o.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06001EA6 RID: 7846 RVA: 0x000D2B73 File Offset: 0x000D0D73
		// (set) Token: 0x06001EA7 RID: 7847 RVA: 0x000D2B7C File Offset: 0x000D0D7C
		internal virtual Label Folder
		{
			[CompilerGenerated]
			get
			{
				return this.o_o.0.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.oo.oo0_.);
				Label label = this.o_o.0.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.o_o.0. = value;
				label = this.o_o.0.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001EA8 RID: 7848 RVA: 0x000D2BBF File Offset: 0x000D0DBF
		// (set) Token: 0x06001EA9 RID: 7849 RVA: 0x000D2BC8 File Offset: 0x000D0DC8
		internal virtual Label Connect
		{
			[CompilerGenerated]
			get
			{
				return this.oOO.o00_.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.O.ooOoO0_.);
				Label label = this.oOO.o00_.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.oOO.o00_. = value;
				label = this.oOO.o00_.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001EAA RID: 7850 RVA: 0x000D2C0B File Offset: 0x000D0E0B
		// (set) Token: 0x06001EAB RID: 7851 RVA: 0x000D2C14 File Offset: 0x000D0E14
		internal virtual Label FullView
		{
			[CompilerGenerated]
			get
			{
				return this.o0O0_o.O.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.o.o0Oo00o0.);
				Label label = this.o0O0_o.O.;
				if (label != null)
				{
					label.Click -= value2;
				}
				this.o0O0_o.O. = value;
				label = this.o0O0_o.O.;
				if (label != null)
				{
					label.Click += value2;
				}
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001EAC RID: 7852 RVA: 0x000D2C57 File Offset: 0x000D0E57
		// (set) Token: 0x06001EAD RID: 7853 RVA: 0x000D2C60 File Offset: 0x000D0E60
		private virtual Binding bdm
		{
			[CompilerGenerated]
			get
			{
				return this.o00O_0OO._.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ConvertEventHandler value2 = new ConvertEventHandler(this.o.o0Oo00o0.);
				Binding binding = this.o00O_0OO._.;
				if (binding != null)
				{
					binding.Parse -= value2;
				}
				this.o00O_0OO._. = value;
				binding = this.o00O_0OO._.;
				if (binding != null)
				{
					binding.Parse += value2;
				}
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001EAE RID: 7854 RVA: 0x000D2CA3 File Offset: 0x000D0EA3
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

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001EAF RID: 7855 RVA: 0x000D2CD4 File Offset: 0x000D0ED4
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

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x000D2D06 File Offset: 0x000D0F06
		// (set) Token: 0x06001EB1 RID: 7857 RVA: 0x000D2D0E File Offset: 0x000D0F0E
		public bool AutoUpdate
		{
			get
			{
				return this.oOO_.OoO0.;
			}
			set
			{
				this.oOO_.OoO0. = value;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001EB2 RID: 7858 RVA: 0x000D2D17 File Offset: 0x000D0F17
		// (set) Token: 0x06001EB3 RID: 7859 RVA: 0x000D2D1F File Offset: 0x000D0F1F
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.ooo0O0_0._.;
			}
			set
			{
				this.ooo0O0_0._. = value;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001EB4 RID: 7860 RVA: 0x000D2D28 File Offset: 0x000D0F28
		// (set) Token: 0x06001EB5 RID: 7861 RVA: 0x000D2D30 File Offset: 0x000D0F30
		internal FTPClient FTPclient
		{
			get
			{
				return this.ooo0O0_0._.;
			}
			set
			{
				this.ooo0O0_0._. = value;
				this.Manager.Visible = (value != null);
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001EB6 RID: 7862 RVA: 0x000D2D48 File Offset: 0x000D0F48
		// (set) Token: 0x06001EB7 RID: 7863 RVA: 0x000D2D50 File Offset: 0x000D0F50
		public bool DoubleClickOpen
		{
			get
			{
				return this.O0.O_Ooo00O0.;
			}
			set
			{
				this.O0.O_Ooo00O0. = value;
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x000D2D59 File Offset: 0x000D0F59
		// (set) Token: 0x06001EB9 RID: 7865 RVA: 0x000D2D64 File Offset: 0x000D0F64
		public string FileString
		{
			get
			{
				return this.ooo0O0_0._.;
			}
			set
			{
				if (Operators.CompareString(this.ooo0O0_0._., value, true) != 0)
				{
					this.ooo0O0_0._. = value;
					List<string> list = new List<string>();
					this.ListBox1.Items.Clear();
					if (Operators.CompareString(value, "", true) > 0)
					{
						list.AddRange(value.Split(new char[]
						{
							'\n',
							'\r'
						}, StringSplitOptions.RemoveEmptyEntries));
					}
					this.ListBox1.Items.AddRange(list.ToArray());
					if (this.ListBox1.Items.Count > 0)
					{
						this.ListBox1.SelectedIndex = 0;
					}
				}
			}
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x000D2E00 File Offset: 0x000D1000
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.o0Oo00o0.())
			{
				try
				{
					foreach (string a_ in OooOOoOOo.Oo._oOo0Oo__oo.(this.Table.Current.DataRow, this.DataColumn, this.FTPclient, ""))
					{
						if (!this.o.o0Oo00o0.(a_))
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
			}
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x000D2E80 File Offset: 0x000D1080
		internal bool <<EMPTY_NAME>>(string A_0)
		{
			bool result;
			if (Operators.CompareString(A_0, "", true) > 0)
			{
				string text = this.ooo0O0_0._.;
				if (Operators.CompareString(this.ooo0O0_0._., "", true) > 0)
				{
					this.ooo0O0_0._. += "\r\n";
				}
				this.ooo0O0_0._. += A_0;
				int maxLength = this.DataColumn.BaseColumn.MaxLength;
				if (this.ooo0O0_0._..Length > maxLength && maxLength > -1)
				{
					this.ooo0O0_0._. = text;
					MessageBox.Show("文件路径长度超过当前列允许输入的最大长度；请在菜单中，执行\"更改列\"命令，调整列的长度属性，或将列类型改为备注型。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = false;
				}
				else
				{
					this.ListBox1.Items.Add(A_0);
					this.bd.WriteValue();
					this.ListBox1.SelectedIndex = this.ListBox1.Items.Count - 1;
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x000D2F60 File Offset: 0x000D1160
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.o0Oo00o0.())
			{
				string text = OooOOoOOo.Oo._oOo0Oo__oo.(this.Table.Current.DataRow, this.DataColumn, this.FTPclient, "");
				if (Operators.CompareString(text, "", true) > 0)
				{
					this.o.o0Oo00o0.(text);
				}
			}
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x000D2FB4 File Offset: 0x000D11B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.o0Oo00o0.() && this.ListBox1.SelectedIndex >= 0)
			{
				string a_ = this.ListBox1.SelectedItem.ToString();
				this.o.o0Oo00o0.(a_);
			}
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x000D2FF0 File Offset: 0x000D11F0
		internal void <<EMPTY_NAME>>(string A_0)
		{
			int num = -1;
			int num2 = this.ListBox1.Items.Count - 1;
			for (int i = 0; i <= num2; i++)
			{
				if (Operators.CompareString(this.ListBox1.Items[i].ToString(), A_0, true) == 0)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				if (!A_0.StartsWith("[") || !A_0.EndsWith("]"))
				{
					DataRow dataRow = this.Table.Current.DataRow;
					DataCol a_ = this.DataColumn;
					if (!OooOOoOOo.oooOoo.Oo.(dataRow, a_, A_0))
					{
						return;
					}
				}
				this.ListBox1.Items.RemoveAt(num);
				string text = "";
				int num3 = this.ListBox1.Items.Count - 1;
				for (int j = 0; j <= num3; j++)
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += "\r\n";
					}
					text += this.ListBox1.Items[j].ToString();
				}
				this.ooo0O0_0._. = text;
				this.bd.WriteValue();
				if (num <= this.ListBox1.Items.Count - 1)
				{
					this.ListBox1.SelectedIndex = num;
					return;
				}
				if (this.ListBox1.Items.Count > 0)
				{
					this.ListBox1.SelectedIndex = this.ListBox1.Items.Count - 1;
				}
			}
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x000D3160 File Offset: 0x000D1360
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.o0Oo00o0.())
			{
				DataRow dataRow = this.Table.Current.DataRow;
				DataCol a_ = this.DataColumn;
				while (this.ListBox1.Items.Count > 0)
				{
					string a_2 = this.ListBox1.Items[0].ToString();
					if (!OooOOoOOo.oooOoo.Oo.(dataRow, a_, a_2))
					{
						break;
					}
					this.ListBox1.Items.RemoveAt(0);
				}
				if (this.ListBox1.Items.Count == 0)
				{
					this.ooo0O0_0._. = "";
				}
				else
				{
					string text = "";
					int num = this.ListBox1.Items.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "\r\n";
						}
						text += this.ListBox1.Items[i].ToString();
					}
					this.ooo0O0_0._. = text;
				}
				this.bd.WriteValue();
			}
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x000D326C File Offset: 0x000D146C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Open.Enabled && this.ListBox1.SelectedIndex >= 0)
			{
				DataRow dataRow = this.Table.Current.DataRow;
				DataCol a_ = this.DataColumn;
				string text = this.ListBox1.SelectedItem.ToString();
				if (this.FTPclient != null)
				{
					FTPDownloadEventArgs ftpdownloadEventArgs = new FTPDownloadEventArgs(text, DateTime.MinValue, this.FTPclient.FTPName);
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeDownload", new object[]
					{
						ftpdownloadEventArgs
					}, true, "FTP", false);
					if (ftpdownloadEventArgs.Cancel || ftpdownloadEventArgs.CancelAll)
					{
						return;
					}
				}
				bool flag = OooOOoOOo.o__o0__O_0O.0_.(dataRow, a_, this.FTPclient, text, this.AutoUpdate);
				if (this.FTPclient != null && flag)
				{
					FTPDownloadEventArgs ftpdownloadEventArgs2 = new FTPDownloadEventArgs(text, DateTime.MinValue, this.FTPclient.FTPName);
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "AfterDownload", new object[]
					{
						ftpdownloadEventArgs2
					}, true, "FTP", false);
				}
			}
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x000D3371 File Offset: 0x000D1571
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Open.Enabled && this.DoubleClickOpen)
			{
				this.O_.OO_0OoO_o.(this.Open, new EventArgs());
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001EC2 RID: 7874 RVA: 0x000D339C File Offset: 0x000D159C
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

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001EC3 RID: 7875 RVA: 0x000D3404 File Offset: 0x000D1604
		internal DataCol DataColumn
		{
			get
			{
				DataTable dataTable = ((OOOoO__0_o0)this.bd.DataSource).oo_Oo_Oo._oo.();
				return OO_00oOO.DataTables[dataTable.TableName].DataCols[this.bd.BindingMemberInfo.BindingField];
			}
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x000D3454 File Offset: 0x000D1654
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

		// Token: 0x06001EC5 RID: 7877 RVA: 0x000D356C File Offset: 0x000D176C
		private void <<EMPTY_NAME>>(object A_0, ConvertEventArgs A_1)
		{
			DataRowView dataRowView = (DataRowView)this.bd.BindingManagerBase.Current;
			string bindingField = this.bd.BindingMemberInfo.BindingField;
			if (Operators.CompareString(A_1.Value.ToString(), dataRowView[bindingField].ToString(), true) != 0)
			{
				this.Table.O00O00oO.Oo0..oOoo0oOOo_._Oo.(new Oo_0OoOoO(this.Table, dataRowView.Row, bindingField));
			}
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x000D35E4 File Offset: 0x000D17E4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oOO_.OoO0. == null)
			{
				this.oOO_.OoO0. = this.FTPclient.o_O0oo.O___0.();
				this.oOO_.OoO0..OO.oo_O_OO. = this.FTPclient.OO.oo_O_OO.;
			}
			this.oOO_.OoO0..OpenManager();
			this.FTPclient.OO.oo_O_OO. = this.oOO_.OoO0..OO.oo_O_OO.;
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x000D3644 File Offset: 0x000D1844
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.ListBox1.SelectedIndex >= 0)
			{
				DataRow dataRow = this.Table.Current.DataRow;
				DataCol a_ = this.DataColumn;
				string text = this.ListBox1.SelectedItem.ToString();
				if (!text.StartsWith("[") || !text.EndsWith("]"))
				{
					OooOOoOOo.o__o0__O_0O.0_.(dataRow, a_, this.FTPclient, text, this.AutoUpdate);
				}
			}
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x000D36B8 File Offset: 0x000D18B8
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

		// Token: 0x06001EC9 RID: 7881 RVA: 0x000D3714 File Offset: 0x000D1914
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.FTPclient == null)
			{
				this.Connect.Visible = false;
			}
			if (base.Parent == null && this.FTPclient != null)
			{
				if (this.FTPclient.Connected)
				{
					this.FTPclient.Close();
				}
				this.FTPclient = null;
			}
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x000D3764 File Offset: 0x000D1964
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
				pictureViewer.Manager.Enabled = this.Manager.Enabled;
				pictureViewer.lblConnect.Enabled = this.Connect.Enabled;
				pictureViewer.Add.Visible = this.Add.Visible;
				pictureViewer.Delete.Visible = this.Delete.Visible;
				pictureViewer.Clear.Visible = this.Clear.Visible;
				pictureViewer.Open.Visible = this.Open.Visible;
				pictureViewer.Manager.Visible = this.Manager.Visible;
				pictureViewer.lblConnect.Visible = this.Connect.Visible;
				base.DataBindings[0].WriteValue();
				o_u3002_u.ooo_O.o_0OO00.().DataBindings.Add("ImageFiles", RuntimeHelpers.GetObjectValue(base.DataBindings[0].DataSource), base.DataBindings[0].BindingMemberInfo.BindingMember);
				o_u3002_u.ShowDialog();
				o_u3002_u.Dispose();
				base.DataBindings[0].ReadValue();
			}
		}

		// Token: 0x04000CE1 RID: 3297
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000CE2 RID: 3298
		[CompilerGenerated]
		[AccessedThroughProperty("ListBox1")]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04000CE3 RID: 3299
		[AccessedThroughProperty("Clear")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000CE4 RID: 3300
		[CompilerGenerated]
		[AccessedThroughProperty("Open")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000CE5 RID: 3301
		[AccessedThroughProperty("Add")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000CE6 RID: 3302
		[AccessedThroughProperty("Delete")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000CE7 RID: 3303
		[CompilerGenerated]
		[AccessedThroughProperty("SplitContainer1")]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x04000CE8 RID: 3304
		[AccessedThroughProperty("Manager")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000CE9 RID: 3305
		[CompilerGenerated]
		[AccessedThroughProperty("FlowLayoutPanel1")]
		private FlowLayoutPanel <<EMPTY_NAME>>;

		// Token: 0x04000CEA RID: 3306
		[AccessedThroughProperty("SaveAs")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000CEB RID: 3307
		[CompilerGenerated]
		[AccessedThroughProperty("Folder")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000CEC RID: 3308
		[CompilerGenerated]
		[AccessedThroughProperty("Connect")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000CED RID: 3309
		[CompilerGenerated]
		[AccessedThroughProperty("FullView")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000CEE RID: 3310
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000CEF RID: 3311
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000CF0 RID: 3312
		private string <<EMPTY_NAME>>;

		// Token: 0x04000CF1 RID: 3313
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04000CF2 RID: 3314
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000CF3 RID: 3315
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000CF4 RID: 3316
		[CompilerGenerated]
		[AccessedThroughProperty("bdm")]
		private Binding <<EMPTY_NAME>>;

		// Token: 0x04000CF5 RID: 3317
		private FTPClient <<EMPTY_NAME>>;
	}
}
