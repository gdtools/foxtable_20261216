using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ADODB;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;
using MSDASC;

namespace Foxtable
{
	// Token: 0x0200037E RID: 894
	[DesignerGenerated]
	internal partial class O\u3000\u3000\u3000o\u3000 : Form
	{
		// Token: 0x060038F7 RID: 14583 RVA: 0x001888B6 File Offset: 0x00186AB6
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.o_0.00_o_O0. != null)
			{
				this.o_0.00_o_O0..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x060038F8 RID: 14584 RVA: 0x001888D8 File Offset: 0x00186AD8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O._00O0.(new C1TextBox());
			this.o0oOO.o0.(new C1Button());
			this.O._00O0.(new C1Button());
			this.oOO0000O.0.(new C1Button());
			this.O_0O_.o.(new C1Button());
			this.O._00O0.(new Label());
			base.SuspendLayout();
			this.O._00O0.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.O._00O0.().Location = new Point(12, 38);
			this.O._00O0.().Multiline = true;
			this.O._00O0.().Name = "TextBox1";
			this.O._00O0.().ScrollBars = ScrollBars.Vertical;
			this.O._00O0.().Size = new Size(630, 295);
			this.O._00O0.().TabIndex = 0;
			this.o_00_o_O.o0_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.o_00_o_O.o0_.().Location = new Point(12, 351);
			this.o_00_o_O.o0_.().Name = "btnCreator";
			this.o_00_o_O.o0_.().Size = new Size(75, 23);
			this.o_00_o_O.o0_.().TabIndex = 1;
			this.o_00_o_O.o0_.().Text = "生成器";
			this.o_00_o_O.o0_.().UseVisualStyleBackColor = true;
			this.Ooo.OOOOoo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.Ooo.OOOOoo.().Location = new Point(486, 351);
			this.Ooo.OOOOoo.().Name = "btnOK";
			this.Ooo.OOOOoo.().Size = new Size(75, 23);
			this.Ooo.OOOOoo.().TabIndex = 3;
			this.Ooo.OOOOoo.().Text = "确定";
			this.Ooo.OOOOoo.().UseVisualStyleBackColor = true;
			this.ooOoO0o._.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.ooOoO0o._.().DialogResult = DialogResult.Cancel;
			this.ooOoO0o._.().Location = new Point(567, 351);
			this.ooOoO0o._.().Name = "btnCancel";
			this.ooOoO0o._.().Size = new Size(75, 23);
			this.ooOoO0o._.().TabIndex = 4;
			this.ooOoO0o._.().Text = "取消";
			this.ooOoO0o._.().UseVisualStyleBackColor = true;
			this.O_0O_.o.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.O_0O_.o.().Location = new Point(94, 351);
			this.O_0O_.o.().Name = "Button1";
			this.O_0O_.o.().Size = new Size(75, 23);
			this.O_0O_.o.().TabIndex = 2;
			this.O_0O_.o.().Text = "预览";
			this.O_0O_.o.().UseVisualStyleBackColor = true;
			this.O._00O0.().AutoSize = true;
			this.O._00O0.().Location = new Point(10, 16);
			this.O._00O0.().Name = "Label1";
			this.O._00O0.().Size = new Size(107, 12);
			this.O._00O0.().TabIndex = 5;
			this.O._00O0.().Text = "请输入连接字符串:";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(655, 387);
			base.Controls.Add(this.O._00O0.());
			base.Controls.Add(this.O_0O_.o.());
			base.Controls.Add(this.ooOoO0o._.());
			base.Controls.Add(this.Ooo.OOOOoo.());
			base.Controls.Add(this.o_00_o_O.o0_.());
			base.Controls.Add(this.O._00O0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o....0..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.Manual;
			this.Text = "外部数据源";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060038F9 RID: 14585 RVA: 0x00188CB0 File Offset: 0x00186EB0
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_0.00_o_O0.;
		}

		// Token: 0x060038FA RID: 14586 RVA: 0x00188CB8 File Offset: 0x00186EB8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_0.00_o_O0. = A_0;
		}

		// Token: 0x060038FB RID: 14587 RVA: 0x00188CC1 File Offset: 0x00186EC1
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0.00_o_O0.;
		}

		// Token: 0x060038FC RID: 14588 RVA: 0x00188CCC File Offset: 0x00186ECC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.ooOoO0o._.);
			C1Button c1Button = this.o_0.00_o_O0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_0.00_o_O0. = A_0;
			c1Button = this.o_0.00_o_O0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060038FD RID: 14589 RVA: 0x00188D0F File Offset: 0x00186F0F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O00.0_0__O.;
		}

		// Token: 0x060038FE RID: 14590 RVA: 0x00188D18 File Offset: 0x00186F18
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Ooo.OOOOoo.);
			C1Button o00.0_0__O. = this.O00.0_0__O.;
			if (o00.0_0__O. != null)
			{
				o00.0_0__O..Click -= value;
			}
			this.O00.0_0__O. = A_0;
			o00.0_0__O. = this.O00.0_0__O.;
			if (o00.0_0__O. != null)
			{
				o00.0_0__O..Click += value;
			}
		}

		// Token: 0x060038FF RID: 14591 RVA: 0x00188D5B File Offset: 0x00186F5B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O._o__O_o0.;
		}

		// Token: 0x06003900 RID: 14592 RVA: 0x00188D63 File Offset: 0x00186F63
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O._o__O_o0. = A_0;
		}

		// Token: 0x06003901 RID: 14593 RVA: 0x00188D6C File Offset: 0x00186F6C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_00._o__o.;
		}

		// Token: 0x06003902 RID: 14594 RVA: 0x00188D74 File Offset: 0x00186F74
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_00_o_O.o0_.);
			C1Button o_00._o__o. = this.O_00._o__o.;
			if (o_00._o__o. != null)
			{
				o_00._o__o..Click -= value;
			}
			this.O_00._o__o. = A_0;
			o_00._o__o. = this.O_00._o__o.;
			if (o_00._o__o. != null)
			{
				o_00._o__o..Click += value;
			}
		}

		// Token: 0x06003903 RID: 14595 RVA: 0x00188DB7 File Offset: 0x00186FB7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_0.00_o_O0.;
		}

		// Token: 0x06003904 RID: 14596 RVA: 0x00188DBF File Offset: 0x00186FBF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_0.00_o_O0. = A_0;
		}

		// Token: 0x06003905 RID: 14597 RVA: 0x00188DC8 File Offset: 0x00186FC8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Connection connection = new ConnectionClass();
			DataLinks dataLinks = new DataLinksClass();
			if (Operators.CompareString(this.O._00O0.().Text, "", true) > 0)
			{
				if (this.O._00O0.().Text.Trim().StartsWith("http://", StringComparison.OrdinalIgnoreCase) || this.O._00O0.().Text.Trim().StartsWith("https://", StringComparison.OrdinalIgnoreCase))
				{
					MessageBox.Show("Web数据源无法使用生成器生成!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				connection.ConnectionString = this.O._00O0.().Text;
			}
			else
			{
				connection.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;";
			}
			try
			{
				IDataSourceLocator dataSourceLocator = dataLinks;
				object obj = connection;
				if (dataSourceLocator.PromptEdit(ref obj) && Operators.CompareString(connection.ConnectionString, "Provider=Microsoft.Jet.OLEDB.4.0;", true) != 0)
				{
					this.O._00O0.().Value = connection.ConnectionString;
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06003906 RID: 14598 RVA: 0x00188EC4 File Offset: 0x001870C4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.O._00O0.().Text.Trim(), "", true) != 0)
			{
				new o\u3000\u30020(this.O._00O0.().Text).O000.o_o_O.();
			}
		}

		// Token: 0x06003907 RID: 14599 RVA: 0x00188EF8 File Offset: 0x001870F8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OleDbConnection oleDbConnection = null;
			OO00OOO oo00OOO = null;
			string text = this.O._00O0.().Text.Trim();
			if (Operators.CompareString(text, "", true) != 0)
			{
				try
				{
					if (text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
					{
						oo00OOO = new OO00OOO(text);
						if (!oo00OOO.o_oo0O.0.())
						{
							return;
						}
					}
					else
					{
						oleDbConnection = new OleDbConnection(this.O._00O0.().Text);
						oleDbConnection.Open();
						oleDbConnection.Close();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("无法连接数据源,错误:\r\n" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (this.o0O0O.O. == null)
				{
					O\u3000\u3000\u3000\u3002\u3000\u3002 o_u3000_u3000_u3000_u3002_u3000_u = new O\u3000\u3000\u3000\u3002\u3000\u3002("新建数据源", "请输入数据源名称:", "");
					o_u3000_u3000_u3000_u3002_u3000_u.OO___.0.(new O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO(this.o_0.00_o_O0.));
					if (o_u3000_u3000_u3000_u3002_u3000_u.ShowDialog() != DialogResult.OK)
					{
						return;
					}
					DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()].NewRow();
					dataRow["Name"] = o_u3000_u3000_u3000_u3002_u3000_u.Value;
					dataRow["ConnectionString"] = o__Oo__OOO0_.o__0__.o0o0O_.(text, O00O0_oo_.O.oO__o.(), o0oO0O0_0__.o_o_oOo_O_._.());
					O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()].Rows.Add(dataRow);
					OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()], true);
					OooOOo.O0o_ooo.o.(O00O0_oo_.O.o0o_.(), O00O0_oo_.oo___O0OO.0.(), O00O0_oo_.Oooo.0_o_O.(), O00O0_oo_.O_._0o_Oo0.(), dataRow, O00O0_oo_.O___.O_0OoO., OO_00oOO.ProjectFile, OO_00oOO.User, O00O0_oo_.O__o00o0.Ooo.);
				}
				else
				{
					if (string.Compare(o__Oo__OOO0_.oo00__O0_._oO.(Conversions.ToString(this.o0O0O.O.["ConnectionString"]), O00O0_oo_.O.oO__o.(), o0oO0O0_0__.o_o_oOo_O_._.()), text) == 0)
					{
						base.DialogResult = DialogResult.OK;
						return;
					}
					if (Operators.CompareString(this.o_0.00_o_O0., "", true) > 0)
					{
						try
						{
							foreach (DataTable dataTable in OO_00oOO.DataTables)
							{
								if (Operators.CompareString(dataTable.ConnectionName, this.o_0.00_o_O0., true) == 0)
								{
									this.o_0.00_o_O0. = true;
									DataTable dataTable2 = new DataTable();
									string text2;
									if (Operators.CompareString(dataTable.DataServer, "", true) > 0)
									{
										text2 = dataTable.HttpSelect;
									}
									else
									{
										text2 = dataTable.frd_SelectCommandString;
									}
									if (oleDbConnection != null)
									{
										new OleDbDataAdapter(text2, oleDbConnection).FillSchema(dataTable2, SchemaType.Source);
									}
									else
									{
										dataTable2 = oo00OOO.o.00_0o.(text2, true);
										if (dataTable2 == null)
										{
											return;
										}
									}
									if (dataTable2 == null || dataTable2.Columns.Count == 0)
									{
										MessageBox.Show("无法加载表\"" + dataTable.Name + "\"，请检查新的数据源中是否包括该表!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
										return;
									}
									if (!dataTable.ooo_oO0O_.o0O.(dataTable2).O_.0o_O0Oo0_oo.)
									{
										return;
									}
								}
							}
						}
						finally
						{
							IEnumerator<DataTable> enumerator;
							if (enumerator != null)
							{
								enumerator.Dispose();
							}
						}
						this.o0O0O.O.["ConnectionString"] = o__Oo__OOO0_.o__0__.o0o0O_.(text, O00O0_oo_.O.oO__o.(), o0oO0O0_0__.o_o_oOo_O_._.());
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()], true);
						if (!this.o_0.00_o_O0.)
						{
							if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.o_0.00_o_O0.))
							{
								O00O0_oo_.oo___O0OO.0.().Remove(this.o_0.00_o_O0.);
							}
							if (O00O0_oo_.O.o0o_.().ContainsKey(this.o_0.00_o_O0.))
							{
								O00O0_oo_.O.o0o_.().Remove(this.o_0.00_o_O0.);
							}
							if (O00O0_oo_.Oooo.0_o_O.().ContainsKey(this.o_0.00_o_O0.))
							{
								O00O0_oo_.Oooo.0_o_O.().Remove(this.o_0.00_o_O0.);
							}
							OooOOo.O0o_ooo.o.(O00O0_oo_.O.o0o_.(), O00O0_oo_.oo___O0OO.0.(), O00O0_oo_.Oooo.0_o_O.(), O00O0_oo_.O_._0o_Oo0.(), this.o0O0O.O., O00O0_oo_.O___.O_0OoO., OO_00oOO.ProjectFile, OO_00oOO.User, O00O0_oo_.O__o00o0.Ooo.);
						}
					}
				}
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x06003908 RID: 14600 RVA: 0x001892F0 File Offset: 0x001874F0
		private void <<EMPTY_NAME>>(O\u3000\u3000\u3000\u3002\u3000\u3002 A_0, ValidateInputTextEventArgs A_1)
		{
			if (Operators.CompareString(A_1.Value, "", true) == 0)
			{
				MessageBox.Show("请输入数据源名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
				return;
			}
			if (O__OO0__O.Oo_.o_00oo.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()].Columns["Name"], A_1.Value))
			{
				MessageBox.Show("已经存在同名数据源！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
			}
		}

		// Token: 0x06003909 RID: 14601 RVA: 0x00189378 File Offset: 0x00187578
		public O\u3000\u3000\u3000o\u3000(DataRow A_0)
		{
			base.FormClosed += this.Ooo.OOOOoo.;
			this.O._00O0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o0O0O.O. = A_0;
			if (A_0 != null)
			{
				this.o_0.00_o_O0. = Conversions.ToString(A_0["Name"]);
			}
		}

		// Token: 0x0600390A RID: 14602 RVA: 0x001893D8 File Offset: 0x001875D8
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001790 RID: 6032
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001791 RID: 6033
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001792 RID: 6034
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001793 RID: 6035
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001794 RID: 6036
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001795 RID: 6037
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001796 RID: 6038
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001797 RID: 6039
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04001798 RID: 6040
		private string <<EMPTY_NAME>>;

		// Token: 0x04001799 RID: 6041
		internal bool <<EMPTY_NAME>>;
	}
}
