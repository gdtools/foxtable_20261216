using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002BD RID: 701
	[DesignerGenerated]
	internal partial class OO\u3000\u3002\u3000\u3000\u3002\u3002_\u3002\u3002\u3000O : o\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000
	{
		// Token: 0x06002634 RID: 9780 RVA: 0x0011A72C File Offset: 0x0011892C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0.0oOoO_. != null)
				{
					this.o0.0oOoO_..Dispose();
				}
			}
			finally
			{
				base.oo.ooO__oo00__.(A_0);
			}
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x0011A76C File Offset: 0x0011896C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o0.0oOoO_.(new C1Button());
			this.O._O_O__.(new C1Button());
			this.O000Oooo.O_.(new C1Button());
			this.oOo00o_.__O.(new C1Button());
			base.SuspendLayout();
			this.O._O_O__.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.O._O_O__.().Location = new Point(282, 292);
			this.O._O_O__.().Name = "btnSaveAs";
			this.O._O_O__.().Size = new Size(91, 23);
			this.O._O_O__.().TabIndex = 11;
			this.O._O_O__.().Text = "保存为文件";
			this.O._O_O__.().UseVisualStyleBackColor = true;
			this.oOo00o_.__O.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.oOo00o_.__O.().Location = new Point(282, 321);
			this.oOo00o_.__O.().Name = "btnOpen";
			this.oOo00o_.__O.().Size = new Size(91, 23);
			this.oOo00o_.__O.().TabIndex = 12;
			this.oOo00o_.__O.().Text = "从文件生成";
			this.oOo00o_.__O.().UseVisualStyleBackColor = true;
			this.O000Oooo.O_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.O000Oooo.O_.().Location = new Point(293, 420);
			this.O000Oooo.O_.().Name = "btnCancel";
			this.O000Oooo.O_.().Size = new Size(80, 23);
			this.O000Oooo.O_.().TabIndex = 13;
			this.O000Oooo.O_.().Text = "取消";
			this.O000Oooo.O_.().UseVisualStyleBackColor = true;
			this.oOoO.0O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.oOoO.0O.().Location = new Point(210, 420);
			this.oOoO.0O.().Name = "btnOK";
			this.oOoO.0O.().Size = new Size(77, 23);
			this.oOoO.0O.().TabIndex = 14;
			this.oOoO.0O.().Text = "确定";
			this.oOoO.0O.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(384, 455);
			base.Controls.Add(this.oOoO.0O.());
			base.Controls.Add(this.O000Oooo.O_.());
			base.Controls.Add(this.O._O_O__.());
			base.Controls.Add(this.oOo00o_.__O.());
			base.Name = "O0O.o...";
			base.Controls.SetChildIndex(this.oOo00o_.__O.(), 0);
			base.Controls.SetChildIndex(this.O._O_O__.(), 0);
			base.Controls.SetChildIndex(this.O000Oooo.O_.(), 0);
			base.Controls.SetChildIndex(this.oOoO.0O.(), 0);
			base.ResumeLayout(false);
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x0011AA4A File Offset: 0x00118C4A
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0.0oOoO_.;
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x0011AA54 File Offset: 0x00118C54
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOO.0OoO.);
			C1Button c1Button = this.o0.0oOoO_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0.0oOoO_. = A_0;
			c1Button = this.o0.0oOoO_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x0011AA97 File Offset: 0x00118C97
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO0.O000o.;
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x0011AAA0 File Offset: 0x00118CA0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoO.o0oo.);
			C1Button oo0.O000o. = this.OO0.O000o.;
			if (oo0.O000o. != null)
			{
				oo0.O000o..Click -= value;
			}
			this.OO0.O000o. = A_0;
			oo0.O000o. = this.OO0.O000o.;
			if (oo0.O000o. != null)
			{
				oo0.O000o..Click += value;
			}
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x0011AAE3 File Offset: 0x00118CE3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.o00o_00OO_.;
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x0011AAEC File Offset: 0x00118CEC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo_.o__Oo0oOO0.);
			C1Button o.o00o_00OO_. = this.O.o00o_00OO_.;
			if (o.o00o_00OO_. != null)
			{
				o.o00o_00OO_..Click -= value;
			}
			this.O.o00o_00OO_. = A_0;
			o.o00o_00OO_. = this.O.o00o_00OO_.;
			if (o.o00o_00OO_. != null)
			{
				o.o00o_00OO_..Click += value;
			}
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x0011AB2F File Offset: 0x00118D2F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_o00O00OO.o.;
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x0011AB38 File Offset: 0x00118D38
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo_O0O.00oo00o.);
			C1Button o0_o00O00OO.o. = this.O0_o00O00OO.o.;
			if (o0_o00O00OO.o. != null)
			{
				o0_o00O00OO.o..Click -= value;
			}
			this.O0_o00O00OO.o. = A_0;
			o0_o00O00OO.o. = this.O0_o00O00OO.o.;
			if (o0_o00O00OO.o. != null)
			{
				o0_o00O00OO.o..Click += value;
			}
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x0011AB7C File Offset: 0x00118D7C
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			if (this.OoO.o0oo.)
			{
				DialogResult dialogResult = MessageBox.Show("是否保存修改?", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
				if (dialogResult == DialogResult.Yes)
				{
					this.oOoO.0O.().PerformClick();
					return;
				}
				if (dialogResult == DialogResult.Cancel)
				{
					A_1.Cancel = true;
				}
			}
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x0011ABC0 File Offset: 0x00118DC0
		public OO\u3000\u3002\u3000\u3000\u3002\u3002_\u3002\u3002\u3000O(System.Windows.Forms.TreeView A_0)
		{
			base.FormClosing += this.oOoO.0O.;
			base.FormClosed += this.oOoO.0O.;
			this.oOoO.0O.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "Office2013Green");
			this.o0.0oOoO_. = A_0;
			this.Oo._oo.().CheckBoxes = A_0.CheckBoxes;
			Foxtable.WinForm.TreeView treeView = new Foxtable.WinForm.TreeView(this.Oo._oo.());
			string nodesSettingString = null;
			O_0_OoOoO.oo_._0o.(A_0.Nodes, ref nodesSettingString);
			treeView.NodesSettingString = nodesSettingString;
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x0011AC4A File Offset: 0x00118E4A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OoO.o0oo. = false;
			base.Close();
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x0011AC5C File Offset: 0x00118E5C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Foxtable.WinForm.TreeView treeView = new Foxtable.WinForm.TreeView(this.o0.0oOoO_.);
			string nodesSettingString = null;
			O_0_OoOoO.oo_._0o.(this.Oo._oo.().Nodes, ref nodesSettingString);
			treeView.Nodes.Clear();
			treeView.NodesSettingString = nodesSettingString;
			this.OoO.o0oo. = false;
			base.Close();
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x0011ACA8 File Offset: 0x00118EA8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "目录树文件(*.foxtr)|*.foxtr";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				this.OoO.o0oo. = saveFileDialog.FileName;
				this.OoO.o0oo..Save(this.OoO.o0oo., false);
			}
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x0011ACF0 File Offset: 0x00118EF0
		private new void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "目录树文件(*.foxtr)|*.foxtr";
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) != 0)
			{
				openFileDialog.InitialDirectory = OO_00oOO.ProjectPath + "\\Attachments";
			}
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				this.OoO.o0oo..Load(openFileDialog.FileName);
				this.OoO.o0oo. = openFileDialog.FileName;
				if (this.Oo._oo.().Nodes.Count > 0)
				{
					this.Oo._oo.().SelectedNode = this.Oo._oo.().Nodes[0];
					this.Oo._oo.().Focus();
				}
			}
			this.OoO.o0oo. = true;
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x0011AD9D File Offset: 0x00118F9D
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000FD7 RID: 4055
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000FD8 RID: 4056
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000FD9 RID: 4057
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000FDA RID: 4058
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000FDB RID: 4059
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000FDC RID: 4060
		private System.Windows.Forms.TreeView <<EMPTY_NAME>>;
	}
}
