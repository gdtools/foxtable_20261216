using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.Word;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000476 RID: 1142
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class O0\u3000\u3002\u3002\u3000\u3002\u3000 : Form
	{
		// Token: 0x06004DF6 RID: 19958 RVA: 0x00232660 File Offset: 0x00230860
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oO0_oO.o. != null)
				{
					this.oO0_oO.o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06004DF7 RID: 19959 RVA: 0x002326A0 File Offset: 0x002308A0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o0o0O00_.oo_O.(new C1Button());
			this.oOOoo.0___.(new C1Button());
			this.O0o__o.oOooO0.(new PropertyGrid());
			this.o__0_o_0O.o0O.(new C1Button());
			this.Oo.0_oOO0.(new C1Button());
			this.ooo.O0O.(new C1Button());
			this.O0o__o.oOooO0.(new ListBox());
			this.O0o__o.oOooO0.(new C1Button());
			base.SuspendLayout();
			this.O00o0__o.O0o_o.().Location = new Point(402, 251);
			this.O00o0__o.O0o_o.().Name = "btnCancel";
			this.O00o0__o.O0o_o.().Size = new Size(75, 23);
			this.O00o0__o.O0o_o.().TabIndex = 7;
			this.O00o0__o.O0o_o.().Text = "取消";
			this.O00o0__o.O0o_o.().UseVisualStyleBackColor = true;
			this.oo00O_.ooO.().Location = new Point(324, 251);
			this.oo00O_.ooO.().Name = "btnOk";
			this.oo00O_.ooO.().Size = new Size(75, 23);
			this.oo00O_.ooO.().TabIndex = 6;
			this.oo00O_.ooO.().Text = "确定";
			this.oo00O_.ooO.().UseVisualStyleBackColor = true;
			this.Ooo.o_oO0.().Location = new Point(202, 12);
			this.Ooo.o_oO0.().Name = "PropertyGrid1";
			this.Ooo.o_oO0.().Size = new Size(275, 223);
			this.Ooo.o_oO0.().TabIndex = 1;
			this.Ooo.o_oO0.().ToolbarVisible = false;
			this.O0o._0_OoO0_.().Location = new Point(90, 251);
			this.O0o._0_OoO0_.().Name = "btnDelete";
			this.O0o._0_OoO0_.().Size = new Size(75, 23);
			this.O0o._0_OoO0_.().TabIndex = 3;
			this.O0o._0_OoO0_.().Text = "删除";
			this.O0o._0_OoO0_.().UseVisualStyleBackColor = true;
			this.O.o0Oo0O_O0.().Location = new Point(12, 251);
			this.O.o0Oo0O_O0.().Name = "btnAdd";
			this.O.o0Oo0O_O0.().Size = new Size(75, 23);
			this.O.o0Oo0O_O0.().TabIndex = 2;
			this.O.o0Oo0O_O0.().Text = "增加";
			this.O.o0Oo0O_O0.().UseVisualStyleBackColor = true;
			this.Oo.0_oOO0.().Location = new Point(168, 251);
			this.Oo.0_oOO0.().Name = "btnPreview";
			this.Oo.0_oOO0.().Size = new Size(75, 23);
			this.Oo.0_oOO0.().TabIndex = 4;
			this.Oo.0_oOO0.().Text = "预览";
			this.Oo.0_oOO0.().UseVisualStyleBackColor = true;
			this.Ooo.o_oO0.().FormattingEnabled = true;
			this.Ooo.o_oO0.().IntegralHeight = false;
			this.Ooo.o_oO0.().ItemHeight = 12;
			this.Ooo.o_oO0.().Location = new Point(12, 12);
			this.Ooo.o_oO0.().Name = "ListBox1";
			this.Ooo.o_oO0.().Size = new Size(184, 223);
			this.Ooo.o_oO0.().TabIndex = 0;
			this.o0o0O00_.oo_O.().Location = new Point(246, 251);
			this.o0o0O00_.oo_O.().Name = "btnRename";
			this.o0o0O00_.oo_O.().Size = new Size(75, 23);
			this.o0o0O00_.oo_O.().TabIndex = 5;
			this.o0o0O00_.oo_O.().Text = "重命名";
			this.o0o0O00_.oo_O.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(489, 286);
			base.Controls.Add(this.o0o0O00_.oo_O.());
			base.Controls.Add(this.Ooo.o_oO0.());
			base.Controls.Add(this.Oo.0_oOO0.());
			base.Controls.Add(this.O00o0__o.O0o_o.());
			base.Controls.Add(this.oo00O_.ooO.());
			base.Controls.Add(this.Ooo.o_oO0.());
			base.Controls.Add(this.O0o._0_OoO0_.());
			base.Controls.Add(this.O.o0Oo0O_O0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o...o.o.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = "Word报表管理";
			base.ResumeLayout(false);
		}

		// Token: 0x06004DF8 RID: 19960 RVA: 0x00232B31 File Offset: 0x00230D31
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o__o.oOooO0.;
		}

		// Token: 0x06004DF9 RID: 19961 RVA: 0x00232B3C File Offset: 0x00230D3C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0___O.0_O_o.);
			C1Button o0o__o.oOooO0. = this.O0o__o.oOooO0.;
			if (o0o__o.oOooO0. != null)
			{
				o0o__o.oOooO0..Click -= value;
			}
			this.O0o__o.oOooO0. = A_0;
			o0o__o.oOooO0. = this.O0o__o.oOooO0.;
			if (o0o__o.oOooO0. != null)
			{
				o0o__o.oOooO0..Click += value;
			}
		}

		// Token: 0x06004DFA RID: 19962 RVA: 0x00232B7F File Offset: 0x00230D7F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o._oOo0o__0O.;
		}

		// Token: 0x06004DFB RID: 19963 RVA: 0x00232B88 File Offset: 0x00230D88
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOO._OOOO0_.);
			C1Button o0o._oOo0o__0O. = this.O0o._oOo0o__0O.;
			if (o0o._oOo0o__0O. != null)
			{
				o0o._oOo0o__0O..Click -= value;
			}
			this.O0o._oOo0o__0O. = A_0;
			o0o._oOo0o__0O. = this.O0o._oOo0o__0O.;
			if (o0o._oOo0o__0O. != null)
			{
				o0o._oOo0o__0O..Click += value;
			}
		}

		// Token: 0x06004DFC RID: 19964 RVA: 0x00232BCB File Offset: 0x00230DCB
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.oO0_oO.o.;
		}

		// Token: 0x06004DFD RID: 19965 RVA: 0x00232BD4 File Offset: 0x00230DD4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.Ooo.o_oO0.);
			PropertyGrid propertyGrid = this.oO0_oO.o.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged -= value;
			}
			this.oO0_oO.o. = A_0;
			propertyGrid = this.oO0_oO.o.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged += value;
			}
		}

		// Token: 0x06004DFE RID: 19966 RVA: 0x00232C17 File Offset: 0x00230E17
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.O_0_o_O0o.;
		}

		// Token: 0x06004DFF RID: 19967 RVA: 0x00232C20 File Offset: 0x00230E20
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_0O.O0_o.);
			C1Button c1Button = this.o.O_0_o_O0o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.O_0_o_O0o. = A_0;
			c1Button = this.o.O_0_o_O0o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004E00 RID: 19968 RVA: 0x00232C63 File Offset: 0x00230E63
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0O_00OOO.o_0.;
		}

		// Token: 0x06004E01 RID: 19969 RVA: 0x00232C6C File Offset: 0x00230E6C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.OO__Oo_O0_0o.);
			C1Button c1Button = this.o0O_00OOO.o_0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0O_00OOO.o_0. = A_0;
			c1Button = this.o0O_00OOO.o_0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004E02 RID: 19970 RVA: 0x00232CAF File Offset: 0x00230EAF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_O_.O0.;
		}

		// Token: 0x06004E03 RID: 19971 RVA: 0x00232CB8 File Offset: 0x00230EB8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0o._0_OoO0_.);
			C1Button c1Button = this.oO_O_.O0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO_O_.O0. = A_0;
			c1Button = this.oO_O_.O0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004E04 RID: 19972 RVA: 0x00232CFB File Offset: 0x00230EFB
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.oO0_oO.o.;
		}

		// Token: 0x06004E05 RID: 19973 RVA: 0x00232D03 File Offset: 0x00230F03
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.oO0_oO.o. = A_0;
		}

		// Token: 0x06004E06 RID: 19974 RVA: 0x00232D0C File Offset: 0x00230F0C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_0.O.;
		}

		// Token: 0x06004E07 RID: 19975 RVA: 0x00232D14 File Offset: 0x00230F14
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo0.0_.);
			C1Button o0_0.O. = this.O0_0.O.;
			if (o0_0.O. != null)
			{
				o0_0.O..Click -= value;
			}
			this.O0_0.O. = A_0;
			o0_0.O. = this.O0_0.O.;
			if (o0_0.O. != null)
			{
				o0_0.O..Click += value;
			}
		}

		// Token: 0x06004E08 RID: 19976 RVA: 0x00232D57 File Offset: 0x00230F57
		[CompilerGenerated]
		private virtual CurrencyManager <<EMPTY_NAME>>()
		{
			return this.oO0_oO.o.;
		}

		// Token: 0x06004E09 RID: 19977 RVA: 0x00232D60 File Offset: 0x00230F60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(CurrencyManager A_0)
		{
			EventHandler value = new EventHandler(this.O.o0Oo0O_O0.);
			CurrencyManager currencyManager = this.oO0_oO.o.;
			if (currencyManager != null)
			{
				currencyManager.CurrentChanged -= value;
			}
			this.oO0_oO.o. = A_0;
			currencyManager = this.oO0_oO.o.;
			if (currencyManager != null)
			{
				currencyManager.CurrentChanged += value;
			}
		}

		// Token: 0x06004E0A RID: 19978 RVA: 0x00232DA4 File Offset: 0x00230FA4
		public O0\u3000\u3002\u3002\u3000\u3002\u3000()
		{
			base.FormClosed += this.O0o._0_OoO0_.;
			base.Load += this.O_o0O_00.0OO_0.;
			this.oO0_oO.o. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()];
			this.Ooo.o_oO0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06004E0B RID: 19979 RVA: 0x00232E10 File Offset: 0x00231010
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			OooOOoOOo.OoO_0_OoO_._.(this.oO0_oO.o., true);
			WordFunctions.Reports.Load();
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06004E0C RID: 19980 RVA: 0x00232E38 File Offset: 0x00231038
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO0_oO.o. = new DataView(this.oO0_oO.o., "[Table] = '" + OO_00oOO.MainTable.DataTable.Name + "' And [Type] = " + Conversions.ToString(9), "", DataViewRowState.CurrentRows);
			this.Ooo.o_oO0.().DisplayMember = "Name";
			this.Ooo.o_oO0.().DataSource = this.oO0_oO.o.;
			this.O0o__o.oOooO0.((CurrencyManager)this.BindingContext[this.oO0_oO.o.]);
			this.O.o0Oo0O_O0.(this.Ooo.o_oO0.(), null);
		}

		// Token: 0x06004E0D RID: 19981 RVA: 0x00232ECC File Offset: 0x002310CC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OooOOoOOo.OoO_0_OoO_._.(this.oO0_oO.o., true);
			WordFunctions.Reports.Load();
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06004E0E RID: 19982 RVA: 0x00232EEB File Offset: 0x002310EB
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO0_oO.o..RejectChanges();
			WordFunctions.Reports.Load();
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06004E0F RID: 19983 RVA: 0x00232F0C File Offset: 0x0023110C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Ooo.o_oO0.().Position >= 0 && MessageBox.Show("确定要删除选定的报表吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				((DataRowView)this.Ooo.o_oO0.().Current).Delete();
				WordFunctions.Reports.Load();
			}
		}

		// Token: 0x06004E10 RID: 19984 RVA: 0x00232F5C File Offset: 0x0023115C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			DataRow dataRow = this.oO0_oO.o..NewRow();
			dataRow["Table"] = OO_00oOO.MainTable.Name;
			dataRow["Type"] = ExtendTablePropertyTypeEnum.WordReport;
			dataRow["Name"] = O__OO0__O.o_o__0._Oo.(this.oO0_oO.o., this.oO0_oO.o..Columns["Name"], "报表");
			this.oO0_oO.o..Rows.Add(dataRow);
			this.Ooo.o_oO0.().Position = this.Ooo.o_oO0.().Count - 1;
			WordFunctions.Reports.Load();
		}

		// Token: 0x06004E11 RID: 19985 RVA: 0x00233000 File Offset: 0x00231200
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Ooo.o_oO0.().Position >= 0)
			{
				O\u3000\u3000\u3000\u3002\u3000\u3002 o_u3000_u3000_u3000_u3002_u3000_u = new O\u3000\u3000\u3000\u3002\u3000\u3002("重命名", "请输入报表名称:", Conversions.ToString(((DataRowView)this.Ooo.o_oO0.().Current)["Name"]));
				o_u3000_u3000_u3000_u3002_u3000_u.OO___.0.(new O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO(this.O0o__o.oOooO0.));
				if (o_u3000_u3000_u3000_u3002_u3000_u.ShowDialog() == DialogResult.OK)
				{
					((DataRowView)this.Ooo.o_oO0.().Current)["Name"] = o_u3000_u3000_u3000_u3002_u3000_u.Value;
					((DataRowView)this.Ooo.o_oO0.().Current).EndEdit();
				}
			}
			WordFunctions.Reports.Load();
		}

		// Token: 0x06004E12 RID: 19986 RVA: 0x002330A4 File Offset: 0x002312A4
		private void <<EMPTY_NAME>>(O\u3000\u3000\u3000\u3002\u3000\u3002 A_0, ValidateInputTextEventArgs A_1)
		{
			if (Operators.CompareString(A_1.Value, "", true) == 0)
			{
				MessageBox.Show("请输入报表名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
				return;
			}
			if (Operators.CompareString(A_1.Value, A_1.OriginalValue, true) != 0)
			{
				foreach (DataRow dataRow in this.oO0_oO.o..Select("", "", DataViewRowState.CurrentRows))
				{
					if (Operators.CompareString(Conversions.ToString(dataRow["Name"]), A_1.Value, true) == 0 && Conversions.ToInteger(dataRow["Type"]) == 9)
					{
						MessageBox.Show("已经存在同名报表，请输入其它名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						A_1.Cancel = true;
					}
				}
			}
		}

		// Token: 0x06004E13 RID: 19987 RVA: 0x0023316C File Offset: 0x0023136C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Ooo.o_oO0.().Position < 0)
			{
				this.Ooo.o_oO0.().SelectedObject = null;
				return;
			}
			DataRowView dataRowView = (DataRowView)this.Ooo.o_oO0.().Current;
			ReportProperty reportProperty = new ReportProperty();
			if (!dataRowView.Row.IsNull("Property"))
			{
				O__OO0__O.oO_OO0.OOoOO.(reportProperty, Conversions.ToString(dataRowView["Property"]), '\v');
			}
			this.Ooo.o_oO0.().SelectedObject = reportProperty;
		}

		// Token: 0x06004E14 RID: 19988 RVA: 0x002331E1 File Offset: 0x002313E1
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
		{
			((DataRowView)this.Ooo.o_oO0.().Current).Row["Property"] = O__OO0__O.O.__.(RuntimeHelpers.GetObjectValue(this.Ooo.o_oO0.().SelectedObject), false, '\v', false);
		}

		// Token: 0x06004E15 RID: 19989 RVA: 0x0023321C File Offset: 0x0023141C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			WordFunctions.Reports.Load();
			if (this.Ooo.o_oO0.().Position >= 0)
			{
				DataRowView dataRowView = (DataRowView)this.Ooo.o_oO0.().Current;
				WordFunctions.Reports[Conversions.ToString(dataRowView["Name"])].Build();
			}
		}

		// Token: 0x04001FD6 RID: 8150
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001FD7 RID: 8151
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FD8 RID: 8152
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FD9 RID: 8153
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x04001FDA RID: 8154
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FDB RID: 8155
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FDC RID: 8156
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FDD RID: 8157
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04001FDE RID: 8158
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FDF RID: 8159
		private DataView <<EMPTY_NAME>>;

		// Token: 0x04001FE0 RID: 8160
		[CompilerGenerated]
		private CurrencyManager <<EMPTY_NAME>>;

		// Token: 0x04001FE1 RID: 8161
		private DataTable <<EMPTY_NAME>>;
	}
}
