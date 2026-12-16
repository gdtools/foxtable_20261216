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
	// Token: 0x02000269 RID: 617
	[DesignerGenerated]
	internal class FileManager : UserControl
	{
		// Token: 0x06001D42 RID: 7490 RVA: 0x000B9A5A File Offset: 0x000B7C5A
		public FileManager()
		{
			base.ParentChanged += this.o._0o.;
			this.oO_oo._O00O. = true;
			this.oOO_.OoO0. = true;
			this.O0.O_Ooo00O0. = true;
			this.ooO0.0.();
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x000B9A90 File Offset: 0x000B7C90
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

		// Token: 0x06001D44 RID: 7492 RVA: 0x000B9AD0 File Offset: 0x000B7CD0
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

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001D45 RID: 7493 RVA: 0x000BA52E File Offset: 0x000B872E
		// (set) Token: 0x06001D46 RID: 7494 RVA: 0x000BA538 File Offset: 0x000B8738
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

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001D47 RID: 7495 RVA: 0x000BA57B File Offset: 0x000B877B
		// (set) Token: 0x06001D48 RID: 7496 RVA: 0x000BA584 File Offset: 0x000B8784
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

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001D49 RID: 7497 RVA: 0x000BA5C7 File Offset: 0x000B87C7
		// (set) Token: 0x06001D4A RID: 7498 RVA: 0x000BA5D0 File Offset: 0x000B87D0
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

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001D4B RID: 7499 RVA: 0x000BA613 File Offset: 0x000B8813
		// (set) Token: 0x06001D4C RID: 7500 RVA: 0x000BA61C File Offset: 0x000B881C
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

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001D4D RID: 7501 RVA: 0x000BA65F File Offset: 0x000B885F
		// (set) Token: 0x06001D4E RID: 7502 RVA: 0x000BA668 File Offset: 0x000B8868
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

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001D4F RID: 7503 RVA: 0x000BA6AB File Offset: 0x000B88AB
		// (set) Token: 0x06001D50 RID: 7504 RVA: 0x000BA6B3 File Offset: 0x000B88B3
		internal virtual SplitContainer SplitContainer1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001D51 RID: 7505 RVA: 0x000BA6BC File Offset: 0x000B88BC
		// (set) Token: 0x06001D52 RID: 7506 RVA: 0x000BA6C4 File Offset: 0x000B88C4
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

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001D53 RID: 7507 RVA: 0x000BA707 File Offset: 0x000B8907
		// (set) Token: 0x06001D54 RID: 7508 RVA: 0x000BA70F File Offset: 0x000B890F
		internal virtual FlowLayoutPanel FlowLayoutPanel1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x000BA718 File Offset: 0x000B8918
		// (set) Token: 0x06001D56 RID: 7510 RVA: 0x000BA720 File Offset: 0x000B8920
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

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001D57 RID: 7511 RVA: 0x000BA763 File Offset: 0x000B8963
		// (set) Token: 0x06001D58 RID: 7512 RVA: 0x000BA76C File Offset: 0x000B896C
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

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06001D59 RID: 7513 RVA: 0x000BA7AF File Offset: 0x000B89AF
		// (set) Token: 0x06001D5A RID: 7514 RVA: 0x000BA7B8 File Offset: 0x000B89B8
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

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001D5B RID: 7515 RVA: 0x000BA7FB File Offset: 0x000B89FB
		// (set) Token: 0x06001D5C RID: 7516 RVA: 0x000BA804 File Offset: 0x000B8A04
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

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x000BA847 File Offset: 0x000B8A47
		// (set) Token: 0x06001D5E RID: 7518 RVA: 0x000BA850 File Offset: 0x000B8A50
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

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001D5F RID: 7519 RVA: 0x000BA893 File Offset: 0x000B8A93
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

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001D60 RID: 7520 RVA: 0x000BA8C4 File Offset: 0x000B8AC4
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

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001D61 RID: 7521 RVA: 0x000BA8F6 File Offset: 0x000B8AF6
		// (set) Token: 0x06001D62 RID: 7522 RVA: 0x000BA8FE File Offset: 0x000B8AFE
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

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06001D63 RID: 7523 RVA: 0x000BA907 File Offset: 0x000B8B07
		// (set) Token: 0x06001D64 RID: 7524 RVA: 0x000BA90F File Offset: 0x000B8B0F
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

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x000BA918 File Offset: 0x000B8B18
		// (set) Token: 0x06001D66 RID: 7526 RVA: 0x000BA920 File Offset: 0x000B8B20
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

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001D67 RID: 7527 RVA: 0x000BA938 File Offset: 0x000B8B38
		// (set) Token: 0x06001D68 RID: 7528 RVA: 0x000BA940 File Offset: 0x000B8B40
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

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001D69 RID: 7529 RVA: 0x000BA949 File Offset: 0x000B8B49
		// (set) Token: 0x06001D6A RID: 7530 RVA: 0x000BA954 File Offset: 0x000B8B54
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

		// Token: 0x06001D6B RID: 7531 RVA: 0x000BA9F0 File Offset: 0x000B8BF0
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

		// Token: 0x06001D6C RID: 7532 RVA: 0x000BAA70 File Offset: 0x000B8C70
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

		// Token: 0x06001D6D RID: 7533 RVA: 0x000BAB50 File Offset: 0x000B8D50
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

		// Token: 0x06001D6E RID: 7534 RVA: 0x000BABA4 File Offset: 0x000B8DA4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.o0Oo00o0.() && this.ListBox1.SelectedIndex >= 0)
			{
				string a_ = this.ListBox1.SelectedItem.ToString();
				this.o.o0Oo00o0.(a_);
			}
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x000BABE0 File Offset: 0x000B8DE0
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

		// Token: 0x06001D70 RID: 7536 RVA: 0x000BAD50 File Offset: 0x000B8F50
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

		// Token: 0x06001D71 RID: 7537 RVA: 0x000BAE5C File Offset: 0x000B905C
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

		// Token: 0x06001D72 RID: 7538 RVA: 0x000BAF61 File Offset: 0x000B9161
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Open.Enabled && this.DoubleClickOpen)
			{
				this.O_.OO_0OoO_o.(this.Open, new EventArgs());
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x000BAF8C File Offset: 0x000B918C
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

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001D74 RID: 7540 RVA: 0x000BAFF4 File Offset: 0x000B91F4
		internal DataCol DataColumn
		{
			get
			{
				DataTable dataTable = ((OOOoO__0_o0)this.bd.DataSource).oo_Oo_Oo._oo.();
				return OO_00oOO.DataTables[dataTable.TableName].DataCols[this.bd.BindingMemberInfo.BindingField];
			}
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x000BB044 File Offset: 0x000B9244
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

		// Token: 0x06001D76 RID: 7542 RVA: 0x000BB15C File Offset: 0x000B935C
		private void <<EMPTY_NAME>>(object A_0, ConvertEventArgs A_1)
		{
			DataRowView dataRowView = (DataRowView)this.bd.BindingManagerBase.Current;
			string bindingField = this.bd.BindingMemberInfo.BindingField;
			if (Operators.CompareString(A_1.Value.ToString(), dataRowView[bindingField].ToString(), true) != 0)
			{
				this.Table.O00O00oO.Oo0..oOoo0oOOo_._Oo.(new Oo_0OoOoO(this.Table, dataRowView.Row, bindingField));
			}
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x000BB1D4 File Offset: 0x000B93D4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.a == null)
			{
				this.a = this.FTPclient.o_O0oo.O___0.();
				this.a.OO.oo_O_OO. = this.FTPclient.OO.oo_O_OO.;
			}
			this.a.OpenManager();
			this.FTPclient.OO.oo_O_OO. = this.a.OO.oo_O_OO.;
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x000BB234 File Offset: 0x000B9434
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

		// Token: 0x06001D79 RID: 7545 RVA: 0x000BB2A8 File Offset: 0x000B94A8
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

		// Token: 0x06001D7A RID: 7546 RVA: 0x000BB304 File Offset: 0x000B9504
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

		// Token: 0x06001D7B RID: 7547 RVA: 0x000BB354 File Offset: 0x000B9554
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

		// Token: 0x04000C54 RID: 3156
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000C55 RID: 3157
		[CompilerGenerated]
		[AccessedThroughProperty("ListBox1")]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04000C56 RID: 3158
		[CompilerGenerated]
		[AccessedThroughProperty("Clear")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C57 RID: 3159
		[CompilerGenerated]
		[AccessedThroughProperty("Open")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C58 RID: 3160
		[CompilerGenerated]
		[AccessedThroughProperty("Add")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C59 RID: 3161
		[CompilerGenerated]
		[AccessedThroughProperty("Delete")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C5A RID: 3162
		[CompilerGenerated]
		[AccessedThroughProperty("SplitContainer1")]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x04000C5B RID: 3163
		[AccessedThroughProperty("Manager")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C5C RID: 3164
		[AccessedThroughProperty("FlowLayoutPanel1")]
		[CompilerGenerated]
		private FlowLayoutPanel <<EMPTY_NAME>>;

		// Token: 0x04000C5D RID: 3165
		[AccessedThroughProperty("SaveAs")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C5E RID: 3166
		[CompilerGenerated]
		[AccessedThroughProperty("Folder")]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C5F RID: 3167
		[AccessedThroughProperty("Connect")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C60 RID: 3168
		[AccessedThroughProperty("FullView")]
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C61 RID: 3169
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000C62 RID: 3170
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000C63 RID: 3171
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C64 RID: 3172
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04000C65 RID: 3173
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C66 RID: 3174
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C67 RID: 3175
		[AccessedThroughProperty("bdm")]
		[CompilerGenerated]
		private Binding <<EMPTY_NAME>>;

		// Token: 0x04000C68 RID: 3176
		private FTPClient a;
	}
}
