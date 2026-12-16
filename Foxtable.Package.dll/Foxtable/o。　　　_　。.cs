using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;

namespace Foxtable
{
	// Token: 0x02000363 RID: 867
	[DesignerGenerated]
	internal partial class o\u3002\u3000\u3000\u3000_\u3000\u3002 : Form
	{
		// Token: 0x06003620 RID: 13856 RVA: 0x0016DA24 File Offset: 0x0016BC24
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oo_O0Ooo.OoO_. != null)
				{
					this.oo_O0Ooo.OoO_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x0016DA64 File Offset: 0x0016BC64
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oOOoo0oO.o__.(new C1TextBox());
			this.oo.oO0.(new C1TextBox());
			this.oo.oO0.(new C1CheckBox());
			this.oOOoo0oO.o__.(new Label());
			this.OOo__0_o0oo.O.(new C1Button());
			this.oo.oO0.(new Label());
			this.O.O_o__.(new C1Button());
			this.oo.oO0.(new C1Button());
			this.oOOO.o_o.(new Label());
			this.oo.oO0.(new FolderBrowserDialog());
			base.SuspendLayout();
			this.O_OO._oO_.().Location = new Point(14, 77);
			this.O_OO._oO_.().Name = "txtFolder";
			this.O_OO._oO_.().ReadOnly = true;
			this.O_OO._oO_.().Size = new Size(425, 21);
			this.O_OO._oO_.().TabIndex = 1;
			this.OOo__0_o0oo.O.().Location = new Point(14, 28);
			this.OOo__0_o0oo.O.().Name = "txtName";
			this.OOo__0_o0oo.O.().Size = new Size(425, 21);
			this.OOo__0_o0oo.O.().TabIndex = 0;
			this.oo.OOOoOOO_.().AutoCheck = false;
			this.oo.OOOoOOO_.().AutoSize = true;
			this.oo.OOOoOOO_.().Checked = true;
			this.oo.OOOoOOO_.().CheckState = CheckState.Checked;
			this.oo.OOOoOOO_.().Location = new Point(14, 115);
			this.oo.OOOoOOO_.().Name = "chkCreateFolder";
			this.oo.OOOoOOO_.().Size = new Size(108, 16);
			this.oo.OOOoOOO_.().TabIndex = 3;
			this.oo.OOOoOOO_.().Text = "创建专用文件夹";
			this.oo.OOOoOOO_.().UseVisualStyleBackColor = true;
			this.O_OO._oO_.().AutoSize = true;
			this.O_OO._oO_.().Location = new Point(14, 13);
			this.O_OO._oO_.().Name = "Label1";
			this.O_OO._oO_.().Size = new Size(59, 12);
			this.O_OO._oO_.().TabIndex = 9;
			this.O_OO._oO_.().Text = "项目名称:";
			this.oo.OOOoOOO_.().Location = new Point(443, 75);
			this.oo.OOOoOOO_.().Name = "btnFolderBrowser";
			this.oo.OOOoOOO_.().Size = new Size(65, 23);
			this.oo.OOOoOOO_.().TabIndex = 2;
			this.oo.OOOoOOO_.().Text = "浏览(B)";
			this.oo.OOOoOOO_.().UseVisualStyleBackColor = true;
			this.OOo__0_o0oo.O.().AutoSize = true;
			this.OOo__0_o0oo.O.().Location = new Point(14, 62);
			this.OOo__0_o0oo.O.().Name = "Label2";
			this.OOo__0_o0oo.O.().Size = new Size(59, 12);
			this.OOo__0_o0oo.O.().TabIndex = 11;
			this.OOo__0_o0oo.O.().Text = "项目位置:";
			this.OOOo00.oOooO0_.().DialogResult = DialogResult.Cancel;
			this.OOOo00.oOooO0_.().Location = new Point(265, 240);
			this.OOOo00.oOooO0_.().Name = "btnCancel";
			this.OOOo00.oOooO0_.().Size = new Size(75, 23);
			this.OOOo00.oOooO0_.().TabIndex = 6;
			this.OOOo00.oOooO0_.().Text = "取消(&X)";
			this.OOOo00.oOooO0_.().UseVisualStyleBackColor = true;
			this.o0o0_._O_.().Location = new Point(184, 240);
			this.o0o0_._O_.().Name = "btnOK";
			this.o0o0_._O_.().Size = new Size(75, 23);
			this.o0o0_._O_.().TabIndex = 5;
			this.o0o0_._O_.().Text = "确定(&O)";
			this.o0o0_._O_.().UseVisualStyleBackColor = true;
			this.O.O_o__.().Location = new Point(14, 159);
			this.O.O_o__.().Name = "lblDescription";
			this.O.O_o__.().Size = new Size(496, 52);
			this.O.O_o__.().TabIndex = 4;
			this.O.O_o__.().Text = "提示:";
			this.oo.OOOoOOO_.().Description = "系统位置";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(525, 276);
			base.Controls.Add(this.OOOo00.oOooO0_.());
			base.Controls.Add(this.o0o0_._O_.());
			base.Controls.Add(this.O_OO._oO_.());
			base.Controls.Add(this.OOo__0_o0oo.O.());
			base.Controls.Add(this.oo.OOOoOOO_.());
			base.Controls.Add(this.O_OO._oO_.());
			base.Controls.Add(this.oo.OOOoOOO_.());
			base.Controls.Add(this.OOo__0_o0oo.O.());
			base.Controls.Add(this.O.O_o__.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.OO....";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "另存为";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003622 RID: 13858 RVA: 0x0016DF8D File Offset: 0x0016C18D
		[CompilerGenerated]
		public virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OOO__.O_.;
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x0016DF95 File Offset: 0x0016C195
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OOO__.O_. = A_0;
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x0016DF9E File Offset: 0x0016C19E
		[CompilerGenerated]
		public virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O_O0.oOOO.;
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x0016DFA8 File Offset: 0x0016C1A8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			KeyPressEventHandler value = new KeyPressEventHandler(this.oo.oO0.);
			EventHandler value2 = new EventHandler(this.oOOO.o_o.);
			CancelEventHandler value3 = new CancelEventHandler(this.OOO__.O_.);
			C1TextBox o_O0.oOOO. = this.O_O0.oOOO.;
			if (o_O0.oOOO. != null)
			{
				o_O0.oOOO..KeyPress -= value;
				o_O0.oOOO..TextChanged -= value2;
				o_O0.oOOO..Validating -= value3;
			}
			this.O_O0.oOOO. = A_0;
			o_O0.oOOO. = this.O_O0.oOOO.;
			if (o_O0.oOOO. != null)
			{
				o_O0.oOOO..KeyPress += value;
				o_O0.oOOO..TextChanged += value2;
				o_O0.oOOO..Validating += value3;
			}
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x0016E021 File Offset: 0x0016C221
		[CompilerGenerated]
		public virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.OOO__.O_.;
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x0016E029 File Offset: 0x0016C229
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.OOO__.O_. = A_0;
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x0016E032 File Offset: 0x0016C232
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOO__.O_.;
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x0016E03A File Offset: 0x0016C23A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOO__.O_. = A_0;
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x0016E043 File Offset: 0x0016C243
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOO__.O_.;
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x0016E04C File Offset: 0x0016C24C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0oo.O0.);
			C1Button ooo__.O_. = this.OOO__.O_.;
			if (ooo__.O_. != null)
			{
				ooo__.O_..Click -= value;
			}
			this.OOO__.O_. = A_0;
			ooo__.O_. = this.OOO__.O_.;
			if (ooo__.O_. != null)
			{
				ooo__.O_..Click += value;
			}
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x0016E08F File Offset: 0x0016C28F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo__o._O_0.;
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x0016E097 File Offset: 0x0016C297
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo__o._O_0. = A_0;
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x0016E0A0 File Offset: 0x0016C2A0
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo__o._O_0.;
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x0016E0A8 File Offset: 0x0016C2A8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo__o._O_0. = A_0;
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x0016E0B1 File Offset: 0x0016C2B1
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO00O.OoOo.;
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x0016E0BC File Offset: 0x0016C2BC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0o0_._O_.);
			C1Button oo00O.OoOo. = this.OO00O.OoOo.;
			if (oo00O.OoOo. != null)
			{
				oo00O.OoOo..Click -= value;
			}
			this.OO00O.OoOo. = A_0;
			oo00O.OoOo. = this.OO00O.OoOo.;
			if (oo00O.OoOo. != null)
			{
				oo00O.OoOo..Click += value;
			}
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x0016E0FF File Offset: 0x0016C2FF
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO00O.OoOo.;
		}

		// Token: 0x06003633 RID: 13875 RVA: 0x0016E107 File Offset: 0x0016C307
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO00O.OoOo. = A_0;
		}

		// Token: 0x06003634 RID: 13876 RVA: 0x0016E110 File Offset: 0x0016C310
		[CompilerGenerated]
		internal virtual FolderBrowserDialog <<EMPTY_NAME>>()
		{
			return this.OOO__.O_.;
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x0016E118 File Offset: 0x0016C318
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(FolderBrowserDialog A_0)
		{
			this.OOO__.O_. = A_0;
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x0016E124 File Offset: 0x0016C324
		public o\u3002\u3000\u3000\u3000_\u3000\u3002()
		{
			base.Load += this.oo.OOOoOOO_.;
			base.FormClosed += this.oo.OOOoOOO_.;
			this.OOo__0_o0oo.O.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003637 RID: 13879 RVA: 0x0016E176 File Offset: 0x0016C376
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo.OOOoOOO_.().ShowDialog() == DialogResult.OK)
			{
				this.O_OO._oO_.().Value = this.oo.OOOoOOO_.().SelectedPath;
				this.O_OO._oO_.();
				this.O.O_o__.();
			}
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x0016E1A8 File Offset: 0x0016C3A8
		private void <<EMPTY_NAME>>()
		{
			int num = 0;
			try
			{
				foreach (string text in c.oo0o__o00O._.().FileSystem.GetDirectories(this.O_OO._oO_.().Text, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, new string[]
				{
					"管理项目*"
				}))
				{
					if (Versioned.IsNumeric(text.Substring(text.LastIndexOf("\\") + "管理项目".Length + 1)))
					{
						num = Convert.ToInt32(Math.Max((double)num, Conversion.Val(text.Substring(text.LastIndexOf("\\") + "管理项目".Length + 1))));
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
			this.oo_O0Ooo.OoO_. = "管理项目" + Conversions.ToString(num + 1);
			this.OOo__0_o0oo.O.().Value = this.oo_O0Ooo.OoO_.;
		}

		// Token: 0x06003639 RID: 13881 RVA: 0x0016E294 File Offset: 0x0016C494
		public void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.O_OO._oO_.().Text, "", true) == 0 | Operators.CompareString(this.OOo__0_o0oo.O.().Text, "", true) == 0)
			{
				this.O.O_o__.().Text = "";
				return;
			}
			if (!this.O_OO._oO_.().Text.EndsWith("\\"))
			{
				this.O_OO._oO_.().Value = this.O_OO._oO_.().Text + "\\";
			}
			this.O.O_o__.().Text = string.Concat(new string[]
			{
				"将创建: ",
				this.O_OO._oO_.().Text,
				this.OOo__0_o0oo.O.().Text,
				"\\",
				this.OOo__0_o0oo.O.().Text,
				o0oO0O0_0__.O_oOoOoo._O.()
			});
		}

		// Token: 0x0600363A RID: 13882 RVA: 0x0016E376 File Offset: 0x0016C576
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (A_1.KeyChar == '.')
			{
				A_1.Handled = true;
			}
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x0016E389 File Offset: 0x0016C589
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.O_o__.();
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x0016E394 File Offset: 0x0016C594
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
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
				string text = c.oo0o__o00O._.().FileSystem.GetParentPath(OO_00oOO.ProjectFile);
				IL_1E:
				num2 = 3;
				string text2 = this.O_OO._oO_.().Text + this.OOo__0_o0oo.O.().Text + "\\";
				IL_42:
				num2 = 4;
				this.O_OO._oO_.().Value = this.O_OO._oO_.().Text.Trim();
				IL_5F:
				num2 = 5;
				this.OOo__0_o0oo.O.().Text = this.OOo__0_o0oo.O.().Text.Trim();
				IL_7C:
				num2 = 6;
				if (text.EndsWith("\\"))
				{
					goto IL_99;
				}
				IL_8B:
				num2 = 7;
				text += "\\";
				IL_99:
				num2 = 8;
				if (!(Operators.CompareString(this.O_OO._oO_.().Text, "", true) == 0 | Operators.CompareString(this.OOo__0_o0oo.O.().Text, "", true) == 0))
				{
					goto IL_EB;
				}
				IL_D0:
				num2 = 9;
				MessageBox.Show("请输入项目名称和位置！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_4FC;
				IL_EB:
				num2 = 11;
				if (Operators.CompareString(text.ToLower(), text2.ToLower(), true) != 0)
				{
					goto IL_150;
				}
				IL_103:
				num2 = 12;
				if (Operators.CompareString((this.OOo__0_o0oo.O.().Text + o0oO0O0_0__.O_oOoOoo._O.()).ToLower(), c.oo0o__o00O._.().FileSystem.GetName(OO_00oOO.ProjectFile).ToLower(), true) != 0)
				{
					goto IL_150;
				}
				IL_141:
				num2 = 13;
				base.DialogResult = DialogResult.OK;
				goto IL_4FC;
				IL_150:
				num2 = 15;
				if (!c.oo0o__o00O._.().FileSystem.DirectoryExists(text2))
				{
					goto IL_1A1;
				}
				IL_166:
				num2 = 16;
				if (MessageBox.Show("文件夹 " + this.O_OO._oO_.().Text + this.OOo__0_o0oo.O.().Text + " 已经存在，是否覆盖？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				{
					goto IL_4FC;
				}
				IL_1A1:
				num2 = 18;
				this.Cursor = Cursors.WaitCursor;
				IL_1AF:
				num2 = 19;
				if (c.oo0o__o00O._.().FileSystem.DirectoryExists(text2))
				{
					goto IL_1D9;
				}
				IL_1C5:
				num2 = 20;
				c.oo0o__o00O._.().FileSystem.CreateDirectory(text2);
				IL_1D9:
				num2 = 21;
				if (!c.oo0o__o00O._.().FileSystem.FileExists(text2 + this.OOo__0_o0oo.O.().Text + o0oO0O0_0__.O_oOoOoo._O.()))
				{
					goto IL_22D;
				}
				IL_204:
				num2 = 22;
				c.oo0o__o00O._.().FileSystem.DeleteFile(text2 + this.OOo__0_o0oo.O.().Text + o0oO0O0_0__.O_oOoOoo._O.());
				IL_22D:
				num2 = 23;
				if (Operators.CompareString(text, text2, true) == 0)
				{
					goto IL_3F4;
				}
				IL_23E:
				num2 = 24;
				string[] array = OO_00oOO.ProjectPath.Split(new char[]
				{
					'\\',
					':'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_25E:
				num2 = 25;
				if (Operators.CompareString(Path.GetFileNameWithoutExtension(OO_00oOO.ProjectFile), array[array.Length - 1], true) != 0 || Path.GetFileNameWithoutExtension(OO_00oOO.ProjectFile).Length <= 1)
				{
					goto IL_2EB;
				}
				IL_28E:
				num2 = 26;
				c.oo0o__o00O._.().FileSystem.CopyDirectory(text, text2, true);
				IL_2A4:
				num2 = 27;
				c.oo0o__o00O._.().FileSystem.RenameFile(text2 + c.oo0o__o00O._.().FileSystem.GetName(OO_00oOO.ProjectFile), this.OOo__0_o0oo.O.().Text + o0oO0O0_0__.O_oOoOoo._O.());
				goto IL_3F4;
				IL_2EB:
				num2 = 29;
				c.oo0o__o00O._.().FileSystem.CopyFile(OO_00oOO.ProjectFile, text2 + this.OOo__0_o0oo.O.().Text + o0oO0O0_0__.O_oOoOoo._O.());
				IL_319:
				num2 = 30;
				if (!c.oo0o__o00O._.().FileSystem.DirectoryExists(text + "Images\\"))
				{
					goto IL_362;
				}
				IL_338:
				num2 = 31;
				c.oo0o__o00O._.().FileSystem.CopyDirectory(text + "Images\\", text2 + "Images\\", true);
				IL_362:
				num2 = 32;
				if (!c.oo0o__o00O._.().FileSystem.DirectoryExists(text + "Attachments\\"))
				{
					goto IL_3AB;
				}
				IL_381:
				num2 = 33;
				c.oo0o__o00O._.().FileSystem.CopyDirectory(text + "Attachments\\", text2 + "Attachments\\", true);
				IL_3AB:
				num2 = 34;
				if (!c.oo0o__o00O._.().FileSystem.DirectoryExists(text + "Bin\\"))
				{
					goto IL_3F4;
				}
				IL_3CA:
				num2 = 35;
				c.oo0o__o00O._.().FileSystem.CopyDirectory(text + "Bin\\", text2 + "Bin\\", true);
				IL_3F4:
				num2 = 36;
				OO_00oOO.ProjectFile = text2 + this.OOo__0_o0oo.O.().Text + o0oO0O0_0__.O_oOoOoo._O.();
				IL_413:
				num2 = 37;
				O00O0_oo_.Oo.O_. = c.oo0o__o00O._.().FileSystem.GetParentPath(OO_00oOO.ProjectFile) + "\\Images\\";
				IL_439:
				num2 = 38;
				OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(O00O0_oo_.O_._0o_Oo0.().ConnectionString);
				IL_44D:
				num2 = 39;
				oleDbConnectionStringBuilder.DataSource = OO_00oOO.ProjectFile;
				IL_45C:
				num2 = 40;
				O00O0_oo_.O_._0o_Oo0.().ConnectionString = oleDbConnectionStringBuilder.ConnectionString;
				IL_470:
				num2 = 41;
				O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
				IL_47F:
				num2 = 42;
				OO_00oOO.DataTables.Save();
				IL_48D:
				num2 = 43;
				if (!O00O0_oo_.O.oo__O_0.)
				{
					goto IL_4D1;
				}
				IL_497:
				num2 = 44;
				Main.O0.oOO00..Text = Main.O0.oOO00..oOo_Oo.0Oooo.().Text + " - " + c.oo0o__o00O._.().FileSystem.GetName(OO_00oOO.ProjectFile);
				IL_4D1:
				num2 = 45;
				Main.O0.oOO00..oOo_Oo.0Oooo.().Path = OO_00oOO.ProjectPath + "Bin\\";
				IL_4F2:
				num2 = 46;
				base.DialogResult = DialogResult.OK;
				IL_4FC:
				goto IL_60A;
				IL_501:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_5CB:
				goto IL_5FF;
				IL_5CD:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_5DD:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_5CD;
			}
			IL_5FF:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_60A:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x0016E9D0 File Offset: 0x0016CBD0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo.OOOoOOO_.().RootFolder = Environment.SpecialFolder.MyComputer;
			this.O_OO._oO_.().Value = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\Foxtable项目";
			this.O_OO._oO_.();
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
			{
				this.Text = "保存";
			}
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x0016EA28 File Offset: 0x0016CC28
		private void <<EMPTY_NAME>>(object A_0, CancelEventArgs A_1)
		{
			if (Operators.CompareString(this.OOo__0_o0oo.O.().Text, "", true) > 0 && this.OOo__0_o0oo.O.().Text.IndexOf(".") >= 0)
			{
				this.OOo__0_o0oo.O.().Value = this.OOo__0_o0oo.O.().Text.Replace(".", "");
			}
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x0016EA8B File Offset: 0x0016CC8B
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001645 RID: 5701
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001646 RID: 5702
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001647 RID: 5703
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001648 RID: 5704
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001649 RID: 5705
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400164A RID: 5706
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400164B RID: 5707
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400164C RID: 5708
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400164D RID: 5709
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400164E RID: 5710
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400164F RID: 5711
		[CompilerGenerated]
		private FolderBrowserDialog <<EMPTY_NAME>>;

		// Token: 0x04001650 RID: 5712
		private string <<EMPTY_NAME>>;

		// Token: 0x04001651 RID: 5713
		private const string <<EMPTY_NAME>> = "管理项目";
	}
}
