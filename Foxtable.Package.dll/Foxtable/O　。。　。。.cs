using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.XLS;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000450 RID: 1104
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3002\u3000\u3002\u3002 : Form
	{
		// Token: 0x060048D9 RID: 18649 RVA: 0x001EC26C File Offset: 0x001EA46C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0_O0o._OOO. != null)
				{
					this.o0_O0o._OOO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060048DA RID: 18650 RVA: 0x001EC2AC File Offset: 0x001EA4AC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO._oO_.(new C1Button());
			this.O.____oO_O00.(new C1Button());
			this.oooo0.00__0O.(new PropertyGrid());
			this.o_OoOo__0._O.(new C1Button());
			this.O0_.o_O_00O0.(new C1Button());
			this.o_O0.OO_.(new C1Button());
			this.oooo0.00__0O.(new ListBox());
			this.oooo0.00__0O.(new C1Button());
			((ISupportInitialize)this.O0O.o0O0OO_.()).BeginInit();
			((ISupportInitialize)this.o__0.o_OoOo0Oo.()).BeginInit();
			((ISupportInitialize)this.O0.0OO0_.()).BeginInit();
			((ISupportInitialize)this.O_.0_oOO0_Oo0_.()).BeginInit();
			((ISupportInitialize)this.O0_.o_O_00O0.()).BeginInit();
			((ISupportInitialize)this.oO._oO_.()).BeginInit();
			base.SuspendLayout();
			this.O0O.o0O0OO_.().Location = new Point(402, 251);
			this.O0O.o0O0OO_.().Name = "btnCancel";
			this.O0O.o0O0OO_.().Size = new Size(75, 23);
			this.O0O.o0O0OO_.().TabIndex = 7;
			this.O0O.o0O0OO_.().Text = "取消";
			this.O0O.o0O0OO_.().UseVisualStyleBackColor = true;
			this.o__0.o_OoOo0Oo.().Location = new Point(324, 251);
			this.o__0.o_OoOo0Oo.().Name = "btnOk";
			this.o__0.o_OoOo0Oo.().Size = new Size(75, 23);
			this.o__0.o_OoOo0Oo.().TabIndex = 6;
			this.o__0.o_OoOo0Oo.().Text = "确定";
			this.o__0.o_OoOo0Oo.().UseVisualStyleBackColor = true;
			this.o.OOOo_0.().Location = new Point(202, 12);
			this.o.OOOo_0.().Name = "PropertyGrid1";
			this.o.OOOo_0.().Size = new Size(275, 223);
			this.o.OOOo_0.().TabIndex = 1;
			this.o.OOOo_0.().ToolbarVisible = false;
			this.O0.0OO0_.().Location = new Point(90, 251);
			this.O0.0OO0_.().Name = "btnDelete";
			this.O0.0OO0_.().Size = new Size(75, 23);
			this.O0.0OO0_.().TabIndex = 3;
			this.O0.0OO0_.().Text = "删除";
			this.O0.0OO0_.().UseVisualStyleBackColor = true;
			this.O_.0_oOO0_Oo0_.().Location = new Point(12, 251);
			this.O_.0_oOO0_Oo0_.().Name = "btnAdd";
			this.O_.0_oOO0_Oo0_.().Size = new Size(75, 23);
			this.O_.0_oOO0_Oo0_.().TabIndex = 2;
			this.O_.0_oOO0_Oo0_.().Text = "增加";
			this.O_.0_oOO0_Oo0_.().UseVisualStyleBackColor = true;
			this.O0_.o_O_00O0.().Location = new Point(168, 251);
			this.O0_.o_O_00O0.().Name = "btnPreview";
			this.O0_.o_O_00O0.().Size = new Size(75, 23);
			this.O0_.o_O_00O0.().TabIndex = 4;
			this.O0_.o_O_00O0.().Text = "预览";
			this.O0_.o_O_00O0.().UseVisualStyleBackColor = true;
			this.o.OOOo_0.().FormattingEnabled = true;
			this.o.OOOo_0.().IntegralHeight = false;
			this.o.OOOo_0.().ItemHeight = 12;
			this.o.OOOo_0.().Location = new Point(12, 12);
			this.o.OOOo_0.().Name = "ListBox1";
			this.o.OOOo_0.().Size = new Size(184, 223);
			this.o.OOOo_0.().TabIndex = 0;
			this.oO._oO_.().Location = new Point(246, 251);
			this.oO._oO_.().Name = "btnRename";
			this.oO._oO_.().Size = new Size(75, 23);
			this.oO._oO_.().TabIndex = 5;
			this.oO._oO_.().Text = "重命名";
			this.oO._oO_.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(492, 283);
			base.Controls.Add(this.oO._oO_.());
			base.Controls.Add(this.o.OOOo_0.());
			base.Controls.Add(this.O0_.o_O_00O0.());
			base.Controls.Add(this.O0O.o0O0OO_.());
			base.Controls.Add(this.o__0.o_OoOo0Oo.());
			base.Controls.Add(this.o.OOOo_0.());
			base.Controls.Add(this.O0.0OO0_.());
			base.Controls.Add(this.O_.0_oOO0_Oo0_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.OoO0O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = "Excel报表";
			((ISupportInitialize)this.O0O.o0O0OO_.()).EndInit();
			((ISupportInitialize)this.o__0.o_OoOo0Oo.()).EndInit();
			((ISupportInitialize)this.O0.0OO0_.()).EndInit();
			((ISupportInitialize)this.O_.0_oOO0_Oo0_.()).EndInit();
			((ISupportInitialize)this.O0_.o_O_00O0.()).EndInit();
			((ISupportInitialize)this.oO._oO_.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x060048DB RID: 18651 RVA: 0x001EC7C1 File Offset: 0x001EA9C1
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oooo0.00__0O.;
		}

		// Token: 0x060048DC RID: 18652 RVA: 0x001EC7CC File Offset: 0x001EA9CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoO.O0.);
			C1Button c1Button = this.oooo0.00__0O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oooo0.00__0O. = A_0;
			c1Button = this.oooo0.00__0O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060048DD RID: 18653 RVA: 0x001EC80F File Offset: 0x001EAA0F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooOO00.O000O.;
		}

		// Token: 0x060048DE RID: 18654 RVA: 0x001EC818 File Offset: 0x001EAA18
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__.O.);
			C1Button c1Button = this.ooOO00.O000O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.ooOO00.O000O. = A_0;
			c1Button = this.ooOO00.O000O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060048DF RID: 18655 RVA: 0x001EC85B File Offset: 0x001EAA5B
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.o0_O0o._OOO.;
		}

		// Token: 0x060048E0 RID: 18656 RVA: 0x001EC864 File Offset: 0x001EAA64
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.o.OOOo_0.);
			PropertyGrid propertyGrid = this.o0_O0o._OOO.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged -= value;
			}
			this.o0_O0o._OOO. = A_0;
			propertyGrid = this.o0_O0o._OOO.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged += value;
			}
		}

		// Token: 0x060048E1 RID: 18657 RVA: 0x001EC8A7 File Offset: 0x001EAAA7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.o_0o.;
		}

		// Token: 0x060048E2 RID: 18658 RVA: 0x001EC8B0 File Offset: 0x001EAAB0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.0OO_0_o.);
			C1Button c1Button = this.o.o_0o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.o_0o. = A_0;
			c1Button = this.o.o_0o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060048E3 RID: 18659 RVA: 0x001EC8F3 File Offset: 0x001EAAF3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_O.0OOoOoO.;
		}

		// Token: 0x060048E4 RID: 18660 RVA: 0x001EC8FC File Offset: 0x001EAAFC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooOOO_.O.);
			C1Button o0_O.0OOoOoO. = this.O0_O.0OOoOoO.;
			if (o0_O.0OOoOoO. != null)
			{
				o0_O.0OOoOoO..Click -= value;
			}
			this.O0_O.0OOoOoO. = A_0;
			o0_O.0OOoOoO. = this.O0_O.0OOoOoO.;
			if (o0_O.0OOoOoO. != null)
			{
				o0_O.0OOoOoO..Click += value;
			}
		}

		// Token: 0x060048E5 RID: 18661 RVA: 0x001EC93F File Offset: 0x001EAB3F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_O_.00_0_.;
		}

		// Token: 0x060048E6 RID: 18662 RVA: 0x001EC948 File Offset: 0x001EAB48
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0.0OO0_.);
			C1Button c1Button = this.oO_O_.00_0_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO_O_.00_0_. = A_0;
			c1Button = this.oO_O_.00_0_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060048E7 RID: 18663 RVA: 0x001EC98B File Offset: 0x001EAB8B
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o0_O0o._OOO.;
		}

		// Token: 0x060048E8 RID: 18664 RVA: 0x001EC993 File Offset: 0x001EAB93
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.o0_O0o._OOO. = A_0;
		}

		// Token: 0x060048E9 RID: 18665 RVA: 0x001EC99C File Offset: 0x001EAB9C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_o0_o__0.o0O0.;
		}

		// Token: 0x060048EA RID: 18666 RVA: 0x001EC9A4 File Offset: 0x001EABA4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_0O0ooOO_._o0.);
			C1Button o_o0_o__0.o0O0. = this.O_o0_o__0.o0O0.;
			if (o_o0_o__0.o0O0. != null)
			{
				o_o0_o__0.o0O0..Click -= value;
			}
			this.O_o0_o__0.o0O0. = A_0;
			o_o0_o__0.o0O0. = this.O_o0_o__0.o0O0.;
			if (o_o0_o__0.o0O0. != null)
			{
				o_o0_o__0.o0O0..Click += value;
			}
		}

		// Token: 0x060048EB RID: 18667 RVA: 0x001EC9E7 File Offset: 0x001EABE7
		[CompilerGenerated]
		private virtual CurrencyManager <<EMPTY_NAME>>()
		{
			return this.o0_O0o._OOO.;
		}

		// Token: 0x060048EC RID: 18668 RVA: 0x001EC9F0 File Offset: 0x001EABF0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(CurrencyManager A_0)
		{
			EventHandler value = new EventHandler(this.O_.0_oOO0_Oo0_.);
			CurrencyManager currencyManager = this.o0_O0o._OOO.;
			if (currencyManager != null)
			{
				currencyManager.CurrentChanged -= value;
			}
			this.o0_O0o._OOO. = A_0;
			currencyManager = this.o0_O0o._OOO.;
			if (currencyManager != null)
			{
				currencyManager.CurrentChanged += value;
			}
		}

		// Token: 0x060048ED RID: 18669 RVA: 0x001ECA34 File Offset: 0x001EAC34
		public O\u3000\u3002\u3002\u3000\u3002\u3002()
		{
			base.FormClosed += this.O0.0OO0_.;
			base.Load += this.O0__O0.0OO.;
			this.o0_O0o._OOO. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()];
			this.o.OOOo_0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060048EE RID: 18670 RVA: 0x001ECAA0 File Offset: 0x001EACA0
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			OooOOoOOo.OoO_0_OoO_._.(this.o0_O0o._OOO., true);
			XLSFunctions.Reports.OoO._0_O.();
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x060048EF RID: 18671 RVA: 0x001ECAC8 File Offset: 0x001EACC8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0_O0o._OOO. = new DataView(this.o0_O0o._OOO., "[Table] = '" + OO_00oOO.MainTable.DataTable.Name + "' And [Type] = " + Conversions.ToString(5), "", DataViewRowState.CurrentRows);
			this.o.OOOo_0.().DisplayMember = "Name";
			this.o.OOOo_0.().DataSource = this.o0_O0o._OOO.;
			this.oooo0.00__0O.((CurrencyManager)this.BindingContext[this.o0_O0o._OOO.]);
			this.O_.0_oOO0_Oo0_.(this.o.OOOo_0.(), null);
		}

		// Token: 0x060048F0 RID: 18672 RVA: 0x001ECB5B File Offset: 0x001EAD5B
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OooOOoOOo.OoO_0_OoO_._.(this.o0_O0o._OOO., true);
			XLSFunctions.Reports.OoO._0_O.();
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x060048F1 RID: 18673 RVA: 0x001ECB7A File Offset: 0x001EAD7A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0_O0o._OOO..RejectChanges();
			XLSFunctions.Reports.OoO._0_O.();
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x060048F2 RID: 18674 RVA: 0x001ECB98 File Offset: 0x001EAD98
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.OOOo_0.().Position >= 0 && MessageBox.Show("确定要删除选定的报表吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				((DataRowView)this.o.OOOo_0.().Current).Delete();
				XLSFunctions.Reports.OoO._0_O.();
			}
		}

		// Token: 0x060048F3 RID: 18675 RVA: 0x001ECBE8 File Offset: 0x001EADE8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			DataRow dataRow = this.o0_O0o._OOO..NewRow();
			dataRow["Table"] = OO_00oOO.MainTable.Name;
			dataRow["Type"] = ExtendTablePropertyTypeEnum.ExcelReport;
			dataRow["Name"] = O__OO0__O.o_o__0._Oo.(this.o0_O0o._OOO., this.o0_O0o._OOO..Columns["Name"], "报表");
			this.o0_O0o._OOO..Rows.Add(dataRow);
			this.o.OOOo_0.().Position = this.o.OOOo_0.().Count - 1;
			XLSFunctions.Reports.OoO._0_O.();
		}

		// Token: 0x060048F4 RID: 18676 RVA: 0x001ECC8C File Offset: 0x001EAE8C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.OOOo_0.().Position >= 0)
			{
				O\u3000\u3000\u3000\u3002\u3000\u3002 o_u3000_u3000_u3000_u3002_u3000_u = new O\u3000\u3000\u3000\u3002\u3000\u3002("重命名", "请输入报表名称:", Conversions.ToString(((DataRowView)this.o.OOOo_0.().Current)["Name"]));
				o_u3000_u3000_u3000_u3002_u3000_u.OO___.0.(new O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO(this.oooo0.00__0O.));
				if (o_u3000_u3000_u3000_u3002_u3000_u.ShowDialog() == DialogResult.OK)
				{
					((DataRowView)this.o.OOOo_0.().Current)["Name"] = o_u3000_u3000_u3000_u3002_u3000_u.Value;
					((DataRowView)this.o.OOOo_0.().Current).EndEdit();
				}
			}
			XLSFunctions.Reports.OoO._0_O.();
		}

		// Token: 0x060048F5 RID: 18677 RVA: 0x001ECD30 File Offset: 0x001EAF30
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
				foreach (DataRow dataRow in this.o0_O0o._OOO..Select("", "", DataViewRowState.CurrentRows))
				{
					if (Operators.CompareString(Conversions.ToString(dataRow["Name"]), A_1.Value, true) == 0 && Conversions.ToInteger(dataRow["Type"]) == 5)
					{
						MessageBox.Show("已经存在同名报表，请输入其它名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						A_1.Cancel = true;
					}
				}
			}
		}

		// Token: 0x060048F6 RID: 18678 RVA: 0x001ECDF4 File Offset: 0x001EAFF4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.OOOo_0.().Position < 0)
			{
				this.o.OOOo_0.().SelectedObject = null;
				return;
			}
			DataRowView dataRowView = (DataRowView)this.o.OOOo_0.().Current;
			ReportProperty reportProperty = new ReportProperty();
			if (!dataRowView.Row.IsNull("Property"))
			{
				O__OO0__O.oO_OO0.OOoOO.(reportProperty, Conversions.ToString(dataRowView["Property"]), '\v');
			}
			this.o.OOOo_0.().SelectedObject = reportProperty;
		}

		// Token: 0x060048F7 RID: 18679 RVA: 0x001ECE69 File Offset: 0x001EB069
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
		{
			((DataRowView)this.o.OOOo_0.().Current).Row["Property"] = O__OO0__O.O.__.(RuntimeHelpers.GetObjectValue(this.o.OOOo_0.().SelectedObject), false, '\v', false);
		}

		// Token: 0x060048F8 RID: 18680 RVA: 0x001ECEA4 File Offset: 0x001EB0A4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			XLSFunctions.Reports.OoO._0_O.();
			if (this.o.OOOo_0.().Position >= 0)
			{
				DataRowView dataRowView = (DataRowView)this.o.OOOo_0.().Current;
				XLSFunctions.Reports[Conversions.ToString(dataRowView["Name"])].Build();
			}
		}

		// Token: 0x04001DC3 RID: 7619
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001DC4 RID: 7620
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DC5 RID: 7621
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DC6 RID: 7622
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x04001DC7 RID: 7623
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DC8 RID: 7624
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DC9 RID: 7625
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DCA RID: 7626
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04001DCB RID: 7627
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DCC RID: 7628
		private DataView <<EMPTY_NAME>>;

		// Token: 0x04001DCD RID: 7629
		[CompilerGenerated]
		private CurrencyManager <<EMPTY_NAME>>;

		// Token: 0x04001DCE RID: 7630
		private DataTable <<EMPTY_NAME>>;
	}
}
