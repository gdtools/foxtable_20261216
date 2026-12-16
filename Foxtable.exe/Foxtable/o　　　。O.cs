using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;

namespace Foxtable
{
	// Token: 0x020000D7 RID: 215
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3000\u3002O : Form
	{
		// Token: 0x060009F4 RID: 2548 RVA: 0x000520A0 File Offset: 0x000502A0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O0.0o0O___0O_. != null)
				{
					this.O0.0o0O___0O_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x000520E0 File Offset: 0x000502E0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0.0o0O___0O_. = new Container();
			this.ooOo0_oO0.0oO_.(new C1Button());
			this.ooOo0_oO0.0oO_.(new Label());
			this.ooOo0_oO0.0oO_.(new TreeView());
			this.ooOo0_oO0.0oO_.(new ImageList(this.O0.0o0O___0O_.));
			((ISupportInitialize)this.O_o0.o_0O_.()).BeginInit();
			base.SuspendLayout();
			this.O_o0.o_0O_.().Location = new Point(337, 594);
			this.O_o0.o_0O_.().Name = "btnEncrypt";
			this.O_o0.o_0O_.().Size = new Size(95, 24);
			this.O_o0.o_0O_.().TabIndex = 1;
			this.O_o0.o_0O_.().Text = "开始加密";
			this.O_o0.o_0O_.().UseVisualStyleBackColor = true;
			this.O_o0.o_0O_.().AutoSize = true;
			this.O_o0.o_0O_.().Location = new Point(15, 13);
			this.O_o0.o_0O_.().Name = "Label1";
			this.O_o0.o_0O_.().Size = new Size(119, 12);
			this.O_o0.o_0O_.().TabIndex = 4;
			this.O_o0.o_0O_.().Text = "请选择要加密的函数:";
			this.O_o0.o_0O_.().Location = new Point(17, 41);
			this.O_o0.o_0O_.().Name = "TreeView1";
			this.O_o0.o_0O_.().Size = new Size(415, 533);
			this.O_o0.o_0O_.().TabIndex = 6;
			this.O_o0.o_0O_.().ColorDepth = ColorDepth.Depth8Bit;
			this.O_o0.o_0O_.().ImageSize = new Size(16, 16);
			this.O_o0.o_0O_.().TransparentColor = Color.Transparent;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(446, 631);
			base.Controls.Add(this.O_o0.o_0O_.());
			base.Controls.Add(this.O_o0.o_0O_.());
			base.Controls.Add(this.O_o0.o_0O_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o0.0o...0o";
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "自定义函数加密";
			((ISupportInitialize)this.O_o0.o_0O_.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00052329 File Offset: 0x00050529
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooOo0_oO0.0oO_.;
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00052334 File Offset: 0x00050534
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O00OOoO.__0oOo.);
			C1Button c1Button = this.ooOo0_oO0.0oO_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.ooOo0_oO0.0oO_. = A_0;
			c1Button = this.ooOo0_oO0.0oO_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00052377 File Offset: 0x00050577
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooOo0_oO0.0oO_.;
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0005237F File Offset: 0x0005057F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooOo0_oO0.0oO_. = A_0;
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00052388 File Offset: 0x00050588
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.ooOo0_oO0.0oO_.;
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00052390 File Offset: 0x00050590
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TreeView A_0)
		{
			TreeViewEventHandler value = new TreeViewEventHandler(this.ooOo0_oO0.0oO_.);
			TreeView treeView = this.ooOo0_oO0.0oO_.;
			if (treeView != null)
			{
				treeView.AfterCheck -= value;
			}
			this.ooOo0_oO0.0oO_. = A_0;
			treeView = this.ooOo0_oO0.0oO_.;
			if (treeView != null)
			{
				treeView.AfterCheck += value;
			}
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x000523D3 File Offset: 0x000505D3
		[CompilerGenerated]
		internal virtual ImageList <<EMPTY_NAME>>()
		{
			return this.ooOo0_oO0.0oO_.;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x000523DB File Offset: 0x000505DB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ImageList A_0)
		{
			this.ooOo0_oO0.0oO_. = A_0;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x000523E4 File Offset: 0x000505E4
		public o\u3000\u3000\u3000\u3002O()
		{
			base.Load += this.oO_._.;
			base.FormClosed += this.O_o0.o_0O_.;
			base.Activated += this.O_o0.o_0O_.;
			this.ooOo0_oO0.0oO_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.O_o0.o_0O_.().PathSeparator = "\t";
			this.O_o0.o_0O_.().Images.Add(a.ooO_O_._.());
			this.O_o0.o_0O_.().Images.Add(a.OO0__0._0.());
			this.O_o0.o_0O_.().ImageList = this.O_o0.o_0O_.();
			this.O_o0.o_0O_.().CheckBoxes = true;
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x000524A0 File Offset: 0x000506A0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O\u3002\u3000\u3000\u3002\u3000.Oo.oO_o.(this.O_o0.o_0O_.(), "", null);
			if (this.O_o0.o_0O_.().Nodes.Count > 0)
			{
				this.O_o0.o_0O_.().SelectedNode = this.O_o0.o_0O_.().Nodes[0];
				this.O_o0.o_0O_.().Select();
			}
			this.O_o0.o_0O_.().ExpandAll();
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00052504 File Offset: 0x00050704
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			if (A_1.Action != TreeViewAction.Unknown)
			{
				List<TreeNode> list = new List<TreeNode>();
				O__OO0__O.o_o__0._Oo.(A_1.Node.Nodes, list);
				try
				{
					foreach (TreeNode treeNode in list)
					{
						treeNode.Checked = A_1.Node.Checked;
					}
				}
				finally
				{
					List<TreeNode>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0005257C File Offset: 0x0005077C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = OO_00oOO.FileSys.GetName(OO_00oOO.ProjectFile);
			text = text.Substring(0, text.LastIndexOf("."));
			text = OO_00oOO.ProjectPath + text + "_Encrypt" + o0oO0O0_0__.O_oOoOoo._O.();
			if (!OO_00oOO.FileSys.FileExists(text) || MessageBox.Show("目标文件\r\n\r\n" + text + "\r\n\r\n已经存在,是否覆盖？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
			{
				List<DataRow> list = new List<DataRow>();
				List<TreeNode> list2 = new List<TreeNode>();
				O__OO0__O.o_o__0._Oo.(this.O_o0.o_0O_.().Nodes, list2);
				try
				{
					foreach (TreeNode treeNode in list2)
					{
						if (treeNode.Checked && treeNode.Tag != null)
						{
							DataRow dataRow = (DataRow)treeNode.Tag;
							if (Conversions.ToInteger(dataRow["Type"]) == 9)
							{
								list.Add(dataRow);
							}
						}
					}
				}
				finally
				{
					List<TreeNode>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				if (list.Count == 0)
				{
					MessageBox.Show("请先选择要加密的函数!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				string a_ = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., O00O0_oo_.O.oO__o.().Substring(0, 5)).Substring(0, 5);
				string text2 = O00O0_oo_.O.oO__o.();
				string a_2 = text2.Substring(text2.Length - 5, 5);
				a_2 = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., a_2).Substring(0, 5);
				try
				{
					foreach (DataRow dataRow2 in list)
					{
						string a_3 = dataRow2["Name"].ToString();
						dataRow2["Name"] = "![" + OooOOo.o_o_.O_.(a_3) + "]!";
						if (!dataRow2.IsNull("config"))
						{
							string text3 = dataRow2["Config"].ToString();
							if (text3.StartsWith("[") && text3.EndsWith("]"))
							{
								text3 = text3.TrimStart(new char[]
								{
									'['
								}).TrimEnd(new char[]
								{
									']'
								});
								text3 = o__Oo__OOO0_.oo00__O0_._oO.(text3, "UserFunction", a_);
							}
							else
							{
								text3 = o__Oo__OOO0_.oo00__O0_._oO.(text3, "UserFunction", text2);
							}
							dataRow2["config"] = "![" + o__Oo__OOO0_.o__0__.o0o0O_.(text3, a_2, "UserFunction") + "]!";
						}
					}
				}
				finally
				{
					List<DataRow>.Enumerator enumerator2;
					((IDisposable)enumerator2).Dispose();
				}
				OO_00oOO.FileSys.CopyFile(OO_00oOO.ProjectFile, text, true);
				OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(O00O0_oo_.O_._0o_Oo0.().ConnectionString);
				oleDbConnectionStringBuilder.DataSource = text;
				O00O0_oo_.O_._0o_Oo0.().ConnectionString = oleDbConnectionStringBuilder.ConnectionString;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o0oooO.Oo.()], true);
				oleDbConnectionStringBuilder.DataSource = OO_00oOO.ProjectFile;
				O00O0_oo_.O_._0o_Oo0.().ConnectionString = oleDbConnectionStringBuilder.ConnectionString;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o0oooO.Oo.()].Clear();
				((OleDbDataAdapter)O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o0oooO.Oo.()].ExtendedProperties["DataAdapter"]).Fill(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o0oooO.Oo.()]);
				MessageBox.Show("已经成功生成加密项目\r\n\r\n" + OO_00oOO.FileSys.GetName(text), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				text = OO_00oOO.FileSys.GetName(text);
				text = text.Substring(0, text.LastIndexOf(".") + 1);
				try
				{
					foreach (string text4 in OO_00oOO.FileSys.GetFiles(OO_00oOO.ProjectPath + "bin", SearchOption.SearchTopLevelOnly, new string[0]))
					{
						if (OO_00oOO.FileSys.GetName(text4).StartsWith(text, StringComparison.CurrentCultureIgnoreCase))
						{
							OO_00oOO.FileSys.DeleteFile(text4);
						}
					}
				}
				finally
				{
					IEnumerator<string> enumerator3;
					if (enumerator3 != null)
					{
						enumerator3.Dispose();
					}
				}
				base.Close();
			}
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x000529C4 File Offset: 0x00050BC4
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x000529D6 File Offset: 0x00050BD6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O_o0.o_0O_.().SelectedNode != null)
			{
				this.O_o0.o_0O_.().SelectedNode.EnsureVisible();
			}
		}

		// Token: 0x040003A3 RID: 931
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040003A4 RID: 932
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040003A5 RID: 933
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040003A6 RID: 934
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x040003A7 RID: 935
		[CompilerGenerated]
		private ImageList <<EMPTY_NAME>>;
	}
}
