using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000388 RID: 904
	[DesignerGenerated]
	internal partial class O\u3000\u3000\u3002\u3000\u3002\u3002\u3002\u3002\u3002\u3000o\u3002 : Form
	{
		// Token: 0x06003A0A RID: 14858 RVA: 0x00191A0D File Offset: 0x0018FC0D
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.o0.Oo0O_o. != null)
			{
				this.o0.Oo0O_o..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x06003A0B RID: 14859 RVA: 0x00191A2C File Offset: 0x0018FC2C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o0O.0__O_O.(new ListBox());
			this.o0O.0__O_O.(new C1Button());
			this.O0O_.0O000_o.(new C1Button());
			base.SuspendLayout();
			this.o0O.0__O_O.().FormattingEnabled = true;
			this.o0O.0__O_O.().ItemHeight = 12;
			this.o0O.0__O_O.().Location = new Point(12, 15);
			this.o0O.0__O_O.().Name = "lstTables";
			this.o0O.0__O_O.().Size = new Size(227, 256);
			this.o0O.0__O_O.().TabIndex = 0;
			this.O0O_.0O000_o.().DialogResult = DialogResult.OK;
			this.O0O_.0O000_o.().Location = new Point(249, 15);
			this.O0O_.0O000_o.().Name = "Button1";
			this.O0O_.0O000_o.().Size = new Size(75, 23);
			this.O0O_.0O000_o.().TabIndex = 1;
			this.O0O_.0O000_o.().Text = "确定";
			this.O0O_.0O000_o.().UseVisualStyleBackColor = true;
			this.o0O.0__O_O.().DialogResult = DialogResult.Cancel;
			this.o0O.0__O_O.().Location = new Point(249, 44);
			this.o0O.0__O_O.().Name = "Button2";
			this.o0O.0__O_O.().Size = new Size(75, 23);
			this.o0O.0__O_O.().TabIndex = 2;
			this.o0O.0__O_O.().Text = "取消";
			this.o0O.0__O_O.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(334, 283);
			base.Controls.Add(this.o0O.0__O_O.());
			base.Controls.Add(this.O0O_.0O000_o.());
			base.Controls.Add(this.o0O.0__O_O.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.o.....";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "选择表";
			base.ResumeLayout(false);
		}

		// Token: 0x06003A0C RID: 14860 RVA: 0x00191C4C File Offset: 0x0018FE4C
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o0O.0__O_O.;
		}

		// Token: 0x06003A0D RID: 14861 RVA: 0x00191C54 File Offset: 0x0018FE54
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.o0O.0__O_O. = A_0;
		}

		// Token: 0x06003A0E RID: 14862 RVA: 0x00191C5D File Offset: 0x0018FE5D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0O.0__O_O.;
		}

		// Token: 0x06003A0F RID: 14863 RVA: 0x00191C65 File Offset: 0x0018FE65
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o0O.0__O_O. = A_0;
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x00191C6E File Offset: 0x0018FE6E
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0O_.0O000_o.;
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x00191C76 File Offset: 0x0018FE76
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O0O_.0O000_o. = A_0;
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x00191C80 File Offset: 0x0018FE80
		public O\u3000\u3000\u3002\u3000\u3002\u3002\u3002\u3002\u3002\u3000o\u3002(DataTable A_0, C1FlexGrid A_1)
		{
			base.FormClosed += this.OO.o__0o_o0o.;
			int num2;
			int num5;
			object obj3;
			try
			{
				IL_18:
				int num = 1;
				this.o0O.0__O_O.();
				IL_20:
				num = 2;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_37:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_3E:
				num = 4;
				if (A_0 != null)
				{
					goto IL_A5;
				}
				IL_43:
				num = 5;
				IEnumerator enumerator = O00O0_oo_.o0._OO.().Tables.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataTable dataTable = (DataTable)obj;
					IL_64:
					num = 6;
					this.o0O.0__O_O.().Items.Add(dataTable.TableName);
					IL_7E:
					num = 7;
				}
				IL_88:
				num = 8;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
					goto IL_18A;
				}
				goto IL_18A;
				IL_A5:
				num = 10;
				IEnumerator enumerator2 = O00O0_oo_.o0._OO.().Relations.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					DataRelation dataRelation = (DataRelation)obj2;
					IL_CC:
					num = 11;
					if (dataRelation.ChildTable == A_0)
					{
						IL_DC:
						num = 12;
						int num3 = A_1.Rows.Fixed;
						do
						{
							IL_EC:
							num = 14;
							if (A_1.Rows[num3].IsNode)
							{
								IL_103:
								num = 15;
								if (Operators.CompareString(Conversions.ToString(A_1[num3, 0]), dataRelation.ParentTable.TableName, true) == 0)
								{
									goto IL_163;
								}
							}
							IL_128:
							num = 17;
							num3++;
							IL_131:
							num = 18;
						}
						while (num3 < A_1.Rows.Count);
						IL_143:
						num = 19;
						this.o0O.0__O_O.().Items.Add(dataRelation.ParentTable.TableName);
					}
					IL_163:
					num = 20;
				}
				IL_172:
				num = 21;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
				IL_18A:
				num = 22;
				if (this.o0O.0__O_O.().Items.Count <= 0)
				{
					goto IL_1AF;
				}
				IL_1A0:
				num = 23;
				this.o0O.0__O_O.().SelectedIndex = 0;
				IL_1AF:
				goto IL_261;
				IL_1B4:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_222:
				goto IL_256;
				IL_224:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_234:;
			}
			catch when (endfilter(obj3 is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_224;
			}
			IL_256:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_261:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003A13 RID: 14867 RVA: 0x00191F14 File Offset: 0x00190114
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400180B RID: 6155
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400180C RID: 6156
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x0400180D RID: 6157
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400180E RID: 6158
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
