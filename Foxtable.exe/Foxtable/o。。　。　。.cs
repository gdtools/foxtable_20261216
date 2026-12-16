using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200035A RID: 858
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3000\u3002\u3000\u3002 : Form
	{
		// Token: 0x0600358B RID: 13707 RVA: 0x001728A8 File Offset: 0x00170AA8
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o.OO0oOoO0___. != null)
				{
					this.o.OO0oOoO0___..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600358C RID: 13708 RVA: 0x001728E8 File Offset: 0x00170AE8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0O._Oooo_O_.(new C1ComboBox());
			this.oo0OoO0.__Ooo.(new Label());
			this.O0O._Oooo_O_.(new C1Button());
			this.O0O._Oooo_O_.(new Label());
			this.o00oO_o0._OO00.(new Label());
			this.O0O._Oooo_O_.(new O__OO_OOO_());
			((ISupportInitialize)this.oO0O0.oOooo.()).BeginInit();
			((ISupportInitialize)this.oO0O0.oOooo.()).BeginInit();
			base.SuspendLayout();
			this.oO0O0.oOooo.().AllowSpinLoop = false;
			this.oO0O0.oOooo.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.oO0O0.oOooo.().Cursor = Cursors.Arrow;
			this.oO0O0.oOooo.().DropDownStyle = DropDownStyle.DropDownList;
			this.oO0O0.oOooo.().GapHeight = 0;
			this.oO0O0.oOooo.().ImagePadding = new Padding(0);
			this.oO0O0.oOooo.().ItemsDisplayMember = "";
			this.oO0O0.oOooo.().ItemsValueMember = "";
			this.oO0O0.oOooo.().Location = new Point(12, 30);
			this.oO0O0.oOooo.().Name = "cmbDataSource";
			this.oO0O0.oOooo.().Size = new Size(503, 19);
			this.oO0O0.oOooo.().TabIndex = 1;
			this.oO0O0.oOooo.().Tag = null;
			this.oO0O0.oOooo.().AutoSize = true;
			this.oO0O0.oOooo.().Location = new Point(12, 9);
			this.oO0O0.oOooo.().Name = "Label1";
			this.oO0O0.oOooo.().Size = new Size(83, 12);
			this.oO0O0.oOooo.().TabIndex = 11;
			this.oO0O0.oOooo.().Text = "请选择数据源:";
			this.oO0O0.oOooo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.oO0O0.oOooo.().Location = new Point(440, 322);
			this.oO0O0.oOooo.().Name = "btnPreview";
			this.oO0O0.oOooo.().Size = new Size(75, 24);
			this.oO0O0.oOooo.().TabIndex = 2;
			this.oO0O0.oOooo.().Text = "执行";
			this.oO0O0.oOooo.().UseVisualStyleBackColor = true;
			this.O._o0o00_0oOo.().AutoSize = true;
			this.O._o0o00_0oOo.().Location = new Point(12, 59);
			this.O._o0o00_0oOo.().Name = "Label2";
			this.O._o0o00_0oOo.().Size = new Size(89, 12);
			this.O._o0o00_0oOo.().TabIndex = 9;
			this.O._o0o00_0oOo.().Text = "请输入SQL语句:";
			this.O00_Oo.O000.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.O00_Oo.O000.().Location = new Point(12, 317);
			this.O00_Oo.O000.().Name = "Label3";
			this.O00_Oo.O000.().Size = new Size(410, 23);
			this.O00_Oo.O000.().TabIndex = 13;
			this.O00_Oo.O000.().Text = "提示：表的名称必须用大括号括起来，例如：Select * From {订单}";
			this.oO0O0.oOooo.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.oO0O0.oOooo.().Location = new Point(12, 80);
			this.oO0O0.oOooo.().Name = "txtSql";
			this.oO0O0.oOooo.().Size = new Size(503, 230);
			this.oO0O0.oOooo.().TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(527, 357);
			base.Controls.Add(this.oO0O0.oOooo.());
			base.Controls.Add(this.O00_Oo.O000.());
			base.Controls.Add(this.oO0O0.oOooo.());
			base.Controls.Add(this.oO0O0.oOooo.());
			base.Controls.Add(this.oO0O0.oOooo.());
			base.Controls.Add(this.O._o0o00_0oOo.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o0.0_...o";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = "SQL Excuter";
			((ISupportInitialize)this.oO0O0.oOooo.()).EndInit();
			((ISupportInitialize)this.oO0O0.oOooo.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600358D RID: 13709 RVA: 0x00172CFE File Offset: 0x00170EFE
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O0O._Oooo_O_.;
		}

		// Token: 0x0600358E RID: 13710 RVA: 0x00172D06 File Offset: 0x00170F06
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O0O._Oooo_O_. = A_0;
		}

		// Token: 0x0600358F RID: 13711 RVA: 0x00172D0F File Offset: 0x00170F0F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0O._Oooo_O_.;
		}

		// Token: 0x06003590 RID: 13712 RVA: 0x00172D17 File Offset: 0x00170F17
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0O._Oooo_O_. = A_0;
		}

		// Token: 0x06003591 RID: 13713 RVA: 0x00172D20 File Offset: 0x00170F20
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0O._Oooo_O_.;
		}

		// Token: 0x06003592 RID: 13714 RVA: 0x00172D28 File Offset: 0x00170F28
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO0O0.oOooo.);
			C1Button o0O._Oooo_O_. = this.O0O._Oooo_O_.;
			if (o0O._Oooo_O_. != null)
			{
				o0O._Oooo_O_..Click -= value;
			}
			this.O0O._Oooo_O_. = A_0;
			o0O._Oooo_O_. = this.O0O._Oooo_O_.;
			if (o0O._Oooo_O_. != null)
			{
				o0O._Oooo_O_..Click += value;
			}
		}

		// Token: 0x06003593 RID: 13715 RVA: 0x00172D6B File Offset: 0x00170F6B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O._0oOoo_.;
		}

		// Token: 0x06003594 RID: 13716 RVA: 0x00172D73 File Offset: 0x00170F73
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O._0oOoo_. = A_0;
		}

		// Token: 0x06003595 RID: 13717 RVA: 0x00172D7C File Offset: 0x00170F7C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooo0_oO.0ooooo.;
		}

		// Token: 0x06003596 RID: 13718 RVA: 0x00172D84 File Offset: 0x00170F84
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooo0_oO.0ooooo. = A_0;
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x00172D8D File Offset: 0x00170F8D
		[CompilerGenerated]
		internal virtual O__OO_OOO_ <<EMPTY_NAME>>()
		{
			return this.o.OO0oOoO0___.;
		}

		// Token: 0x06003598 RID: 13720 RVA: 0x00172D95 File Offset: 0x00170F95
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O__OO_OOO_ A_0)
		{
			this.o.OO0oOoO0___. = A_0;
		}

		// Token: 0x06003599 RID: 13721 RVA: 0x00172DA0 File Offset: 0x00170FA0
		public o\u3002\u3002\u3000\u3002\u3000\u3002()
		{
			base.Load += this.O._o0o00_0oOo.;
			base.FormClosed += this.oO0O0.oOooo.;
			this.O0O._Oooo_O_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.oO0O0.oOooo.().O0o_.00_.();
		}

		// Token: 0x0600359A RID: 13722 RVA: 0x00172E00 File Offset: 0x00171000
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO0O0.oOooo.().Items.Add("内部数据源");
			try
			{
				foreach (object obj in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!dataRow.IsNull("Name") && Operators.CompareString(Conversions.ToString(dataRow["Name"]), "", true) > 0)
					{
						this.oO0O0.oOooo.().Items.Add(Conversions.ToString(dataRow["Name"]));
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
			this.oO0O0.oOooo.().SelectedIndex = 0;
		}

		// Token: 0x0600359B RID: 13723 RVA: 0x00172ED8 File Offset: 0x001710D8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.oO0O0.oOooo.().Text, "", true) > 0)
			{
				this.oO0O0.oOooo.().Text = this.oO0O0.oOooo.().Text.Trim(new char[]
				{
					' ',
					'\r',
					'\n'
				});
			}
			if (!this.oO0O0.oOooo.().Text.ToLower().StartsWith("select") && !this.oO0O0.oOooo.().Text.ToLower().StartsWith("transform") && !this.oO0O0.oOooo.().Text.ToLower().StartsWith("exec"))
			{
				SQLCommand sqlcommand = new SQLCommand();
				if (this.oO0O0.oOooo.().SelectedIndex > 0)
				{
					sqlcommand.ConnectionName = this.oO0O0.oOooo.().SelectedItem.ToString();
				}
				sqlcommand.CommandText = this.oO0O0.oOooo.().Text;
				sqlcommand.ExecuteNonQuery();
				return;
			}
			if (this.oO0O0.oOooo.().SelectedIndex == 0)
			{
				new O\u3000\u3002\u3002\u3000\u3000O\u3000O\u3000(O00O0_oo_.O_._0o_Oo0.(), this.oO0O0.oOooo.().Text, null).ShowDialog();
				return;
			}
			OleDbConnection a_ = null;
			OO00OOO a_2 = null;
			if (O00O0_oo_.O.o0o_.().ContainsKey(this.oO0O0.oOooo.().Text))
			{
				a_ = O00O0_oo_.O.o0o_.()[this.oO0O0.oOooo.().Text];
			}
			else
			{
				a_2 = O00O0_oo_.oo___O0OO.0.()[this.oO0O0.oOooo.().Text];
			}
			new O\u3000\u3002\u3002\u3000\u3000O\u3000O\u3000(a_, this.oO0O0.oOooo.().Text, a_2).ShowDialog();
		}

		// Token: 0x0600359C RID: 13724 RVA: 0x0017304F File Offset: 0x0017124F
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001590 RID: 5520
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001591 RID: 5521
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001592 RID: 5522
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001593 RID: 5523
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001594 RID: 5524
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001595 RID: 5525
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001596 RID: 5526
		[CompilerGenerated]
		private O__OO_OOO_ <<EMPTY_NAME>>;
	}
}
