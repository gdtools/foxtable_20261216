using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200026B RID: 619
	[DesignerGenerated]
	internal partial class o\u3002\u3000\u3002\u3002\u30020_\u3002 : DropDownForm
	{
		// Token: 0x06001DBB RID: 7611 RVA: 0x000CBFAC File Offset: 0x000CA1AC
		public o\u3002\u3000\u3002\u3002\u30020_\u3002()
		{
			this.O00.o_OO_o0.();
		}

		// Token: 0x06001DBC RID: 7612 RVA: 0x000CBFBC File Offset: 0x000CA1BC
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O00.o_OO_o0. != null)
				{
					this.O00.o_OO_o0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06001DBD RID: 7613 RVA: 0x000CBFFC File Offset: 0x000CA1FC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O00.o_OO_o0.(new TreeView());
			base.SuspendLayout();
			this.O00.o_OO_o0.().CheckBoxes = true;
			this.O00.o_OO_o0.().Dock = DockStyle.Fill;
			this.O00.o_OO_o0.().ItemHeight = 16;
			this.O00.o_OO_o0.().Location = new Point(0, 0);
			this.O00.o_OO_o0.().Name = "tre";
			this.O00.o_OO_o0.().Size = new Size(262, 339);
			this.O00.o_OO_o0.().TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(262, 339);
			base.Controls.Add(this.O00.o_OO_o0.());
			base.Name = "O.O...0.";
			this.Text = "frmJoinColumnSelecter";
			base.ResumeLayout(false);
		}

		// Token: 0x06001DBE RID: 7614 RVA: 0x000CC0E6 File Offset: 0x000CA2E6
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.O00.o_OO_o0.;
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x000CC0F0 File Offset: 0x000CA2F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TreeView A_0)
		{
			TreeViewEventHandler value = new TreeViewEventHandler(this.O00.o_OO_o0.);
			TreeView o00.o_OO_o0. = this.O00.o_OO_o0.;
			if (o00.o_OO_o0. != null)
			{
				o00.o_OO_o0..AfterCheck -= value;
			}
			this.O00.o_OO_o0. = A_0;
			o00.o_OO_o0. = this.O00.o_OO_o0.;
			if (o00.o_OO_o0. != null)
			{
				o00.o_OO_o0..AfterCheck += value;
			}
		}

		// Token: 0x06001DC0 RID: 7616 RVA: 0x000CC134 File Offset: 0x000CA334
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			int num;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (!this.O00.o_OO_o0.)
				{
					goto IL_385;
				}
				IL_14:
				num2 = 4;
				if (A_1.Action != TreeViewAction.ByMouse && A_1.Action != TreeViewAction.ByKeyboard)
				{
					goto IL_9E;
				}
				IL_28:
				num2 = 5;
				if (A_1.Node.Level != 0)
				{
					goto IL_8A;
				}
				IL_37:
				num2 = 6;
				IEnumerator enumerator = A_1.Node.Nodes.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					TreeNode treeNode = (TreeNode)obj;
					IL_5B:
					num2 = 7;
					treeNode.Checked = false;
					IL_65:
					num2 = 8;
				}
				IL_70:
				num2 = 9;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
					goto IL_9E;
				}
				goto IL_9E;
				IL_8A:
				num2 = 11;
				A_1.Node.Parent.Checked = false;
				IL_9E:
				num2 = 12;
				List<string> list = new List<string>();
				IL_A8:
				num2 = 13;
				if (Operators.CompareString(base.OwnerControl.Text, "", true) <= 0)
				{
					goto IL_EA;
				}
				IL_C4:
				num2 = 14;
				list.AddRange(base.OwnerControl.Text.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries));
				IL_EA:
				num2 = 15;
				if (A_1.Node.Level != 0)
				{
					goto IL_11D;
				}
				IL_FA:
				num2 = 16;
				string text = OooOOoOOo.OoO.0OO00_o.(A_1.Node.Name) + ".*";
				goto IL_1E1;
				IL_11D:
				num2 = 18;
				string text2 = A_1.Node.Name;
				IL_12D:
				num2 = 19;
				bool flag = false;
				IL_133:
				num2 = 20;
				foreach (char c in text2)
				{
					IL_14A:
					num2 = 21;
					if (!char.IsLetterOrDigit(c))
					{
						IL_156:
						num2 = 22;
						flag = true;
						break;
					}
					IL_15E:
					num2 = 24;
				}
				IL_172:
				num2 = 25;
				if (!text2.StartsWith("_") && !flag)
				{
					goto IL_19D;
				}
				IL_187:
				num2 = 26;
				text2 = "[" + text2 + "]";
				IL_19D:
				num2 = 27;
				if (this.O00.o_OO_o0.(A_1.Node.Name) <= 1)
				{
					goto IL_1DB;
				}
				IL_1B4:
				num2 = 28;
				text = OooOOoOOo.OoO.0OO00_o.(A_1.Node.Parent.Name) + "." + text2;
				goto IL_1E1;
				IL_1DB:
				num2 = 30;
				text = text2;
				IL_1E1:
				num2 = 31;
				if (!list.Contains(text) && !list.Contains(text.TrimStart(new char[]
				{
					'['
				}).TrimEnd(new char[]
				{
					']'
				})))
				{
					goto IL_2A5;
				}
				IL_21B:
				num2 = 32;
				if (A_1.Node.Checked)
				{
					goto IL_319;
				}
				IL_22E:
				num2 = 33;
				if (!list.Contains(text))
				{
					goto IL_247;
				}
				IL_23B:
				num2 = 34;
				list.Remove(text);
				IL_247:
				num2 = 35;
				if (!list.Contains(text.TrimStart(new char[]
				{
					'['
				}).TrimEnd(new char[]
				{
					']'
				})))
				{
					goto IL_319;
				}
				IL_277:
				num2 = 36;
				list.Remove(text.TrimStart(new char[]
				{
					'['
				}).TrimEnd(new char[]
				{
					']'
				}));
				goto IL_319;
				IL_2A5:
				num2 = 38;
				if (!A_1.Node.Checked)
				{
					goto IL_2C2;
				}
				IL_2B5:
				num2 = 39;
				list.Add(text);
				goto IL_319;
				IL_2C2:
				num2 = 41;
				text = A_1.Node.Name;
				IL_2D1:
				num2 = 42;
				if (!list.Contains(text))
				{
					goto IL_2EC;
				}
				IL_2DE:
				num2 = 43;
				list.Remove(text);
				goto IL_319;
				IL_2EC:
				num2 = 45;
				text = "[" + text + "]";
				IL_300:
				num2 = 46;
				if (!list.Contains(text))
				{
					goto IL_319;
				}
				IL_30D:
				num2 = 47;
				list.Remove(text);
				IL_319:
				num2 = 48;
				text = "";
				IL_322:
				num2 = 49;
				List<string>.Enumerator enumerator2 = list.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					string str = enumerator2.Current;
					IL_339:
					num2 = 50;
					text = text + "," + str;
					IL_34A:
					num2 = 51;
				}
				IL_356:
				num2 = 52;
				((IDisposable)enumerator2).Dispose();
				IL_366:
				num2 = 53;
				base.OwnerControl.Value = text.Trim(new char[]
				{
					','
				});
				IL_385:
				goto IL_4AF;
				IL_38A:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_470:
				goto IL_4A4;
				IL_472:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_482:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_472;
			}
			IL_4A4:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_4AF:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06001DC1 RID: 7617 RVA: 0x000CC614 File Offset: 0x000CA814
		private int <<EMPTY_NAME>>(string A_0)
		{
			int num;
			try
			{
				foreach (object obj in this.O00.o_OO_o0.().Nodes)
				{
					TreeNode treeNode = (TreeNode)obj;
					try
					{
						IEnumerator enumerator2 = treeNode.Nodes.GetEnumerator();
						while (enumerator2.MoveNext())
						{
							if (Operators.CompareString(((TreeNode)enumerator2.Current).Name, A_0, true) == 0)
							{
								num++;
								break;
							}
						}
					}
					finally
					{
						IEnumerator enumerator2;
						if (enumerator2 is IDisposable)
						{
							(enumerator2 as IDisposable).Dispose();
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
			return num;
		}

		// Token: 0x04000CA5 RID: 3237
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000CA6 RID: 3238
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x04000CA7 RID: 3239
		internal bool <<EMPTY_NAME>>;
	}
}
