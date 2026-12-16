using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003EC RID: 1004
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3002\u3002\u3000 : DropDownForm
	{
		// Token: 0x06004158 RID: 16728 RVA: 0x001D8318 File Offset: 0x001D6518
		public o\u3002\u3002\u3002\u3002\u3000()
		{
			base.Activated += this.o.o_0.;
			base.Load += this.oO00_0.0_.;
			this.o_.0oooooO0O0_. = new StringFormat();
			this.o_.0oooooO0O0_. = 6;
			this.O_O0.0.();
		}

		// Token: 0x06004159 RID: 16729 RVA: 0x001D8368 File Offset: 0x001D6568
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_.0oooooO0O0_. != null)
				{
					this.o_.0oooooO0O0_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600415A RID: 16730 RVA: 0x001D83A8 File Offset: 0x001D65A8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_.0oooooO0O0_.(new System.Windows.Forms.ListBox());
			base.SuspendLayout();
			this.O_O0.0.().Dock = DockStyle.Top;
			this.O_O0.0.().DrawMode = DrawMode.OwnerDrawFixed;
			this.O_O0.0.().FormattingEnabled = true;
			this.O_O0.0.().IntegralHeight = false;
			this.O_O0.0.().ItemHeight = 18;
			this.O_O0.0.().Location = new Point(0, 0);
			this.O_O0.0.().Name = "ListBox";
			this.O_O0.0.().Size = new Size(148, 220);
			this.O_O0.0.().TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.BorderStyle = BorderStyle.None;
			base.ClientSize = new Size(148, 220);
			base.Controls.Add(this.O_O0.0.());
			base.Name = "o....o.O";
			this.Text = "frmListBox";
			base.ResumeLayout(false);
		}

		// Token: 0x0600415B RID: 16731 RVA: 0x001D84B1 File Offset: 0x001D66B1
		[CompilerGenerated]
		internal virtual System.Windows.Forms.ListBox <<EMPTY_NAME>>()
		{
			return this.o_.0oooooO0O0_.;
		}

		// Token: 0x0600415C RID: 16732 RVA: 0x001D84BC File Offset: 0x001D66BC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.ListBox A_0)
		{
			EventHandler value = new EventHandler(this.Oo.0O_00_0o_OO.);
			KeyEventHandler value2 = new KeyEventHandler(this.o_.0oooooO0O0_.);
			DrawItemEventHandler value3 = new DrawItemEventHandler(this.O_O0.0.);
			EventHandler value4 = new EventHandler(this.O_O0.0.);
			System.Windows.Forms.ListBox listBox = this.o_.0oooooO0O0_.;
			if (listBox != null)
			{
				listBox.Click -= value;
				listBox.KeyDown -= value2;
				listBox.DrawItem -= value3;
				listBox.FontChanged -= value4;
			}
			this.o_.0oooooO0O0_. = A_0;
			listBox = this.o_.0oooooO0O0_.;
			if (listBox != null)
			{
				listBox.Click += value;
				listBox.KeyDown += value2;
				listBox.DrawItem += value3;
				listBox.FontChanged += value4;
			}
		}

		// Token: 0x0600415D RID: 16733 RVA: 0x001D855C File Offset: 0x001D675C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O_O0.0.().SelectedIndex >= 0)
			{
				base.OwnerControl.Value = RuntimeHelpers.GetObjectValue(this.Value);
			}
			base.CloseDropDown();
		}

		// Token: 0x0600415E RID: 16734 RVA: 0x001D8588 File Offset: 0x001D6788
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Return || A_1.KeyCode == Keys.Space)
			{
				if (this.O_O0.0.().SelectedIndex >= 0)
				{
					base.OwnerControl.Value = RuntimeHelpers.GetObjectValue(this.Value);
				}
				A_1.SuppressKeyPress = true;
				A_1.Handled = true;
				base.CloseDropDown();
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x0600415F RID: 16735 RVA: 0x001D85E4 File Offset: 0x001D67E4
		private object Value
		{
			get
			{
				object result;
				if (this.O_O0.0.().DataSource == null)
				{
					result = this.O_O0.0.().SelectedItem;
				}
				else
				{
					result = this.O_O0.0.().SelectedValue;
				}
				return result;
			}
		}

		// Token: 0x06004160 RID: 16736 RVA: 0x001D8619 File Offset: 0x001D6819
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O_O0.0.().Focus();
		}

		// Token: 0x06004161 RID: 16737 RVA: 0x001D8627 File Offset: 0x001D6827
		internal int <<EMPTY_NAME>>()
		{
			return this.o_.0oooooO0O0_.;
		}

		// Token: 0x06004162 RID: 16738 RVA: 0x001D862F File Offset: 0x001D682F
		internal void <<EMPTY_NAME>>(int A_0)
		{
			this.o_.0oooooO0O0_. = A_0;
			this.O_O0.0.().ItemHeight = (int)Math.Ceiling((double)(this.O_O0.0.().Font.Size / 9f * 12f)) + A_0;
		}

		// Token: 0x06004163 RID: 16739 RVA: 0x001D8668 File Offset: 0x001D6868
		private void <<EMPTY_NAME>>(object A_0, DrawItemEventArgs A_1)
		{
			if (A_1.Index >= 0)
			{
				A_1.DrawBackground();
				A_1.DrawFocusRectangle();
				string text = "";
				if (this.O_O0.0.().DataSource != null)
				{
					if (base.OwnerControl is oo00o0o_00O)
					{
						Foxtable.WinForm.Form ooo_o._0O_0o0. = ((oo00o0o_00O)base.OwnerControl).ooo_o._0O_0o0.;
						System.Windows.Forms.Control ownerControl = base.OwnerControl;
						ListItemFormatEventArgs listItemFormatEventArgs = new ListItemFormatEventArgs(ownerControl, ooo_o._0O_0o0., (DataRowView)this.O_O0.0.().Items[A_1.Index]);
						string a_ = "ListItemFormat_" + Conversions.ToString(ownerControl.Tag);
						O00O0_oo_.OOoo0_00.O0o_O.(ooo_o._0O_0o0..O0_o_O.oOo., a_, new object[]
						{
							listItemFormatEventArgs
						}, false, ooo_o._0O_0o0..mmname + "," + ownerControl.Name, false);
						if (Operators.CompareString(listItemFormatEventArgs.Text, "", true) > 0)
						{
							text = listItemFormatEventArgs.Text;
						}
					}
					if (Operators.CompareString(text, "", true) == 0)
					{
						DataRowView dataRowView = (DataRowView)this.O_O0.0.().Items[A_1.Index];
						if (Operators.CompareString(this.O_O0.0.().DisplayMember, "", true) > 0)
						{
							text = dataRowView[this.O_O0.0.().DisplayMember].ToString();
						}
						else
						{
							text = dataRowView.ToString();
						}
					}
				}
				else
				{
					text = this.O_O0.0.().Items[A_1.Index].ToString();
				}
				A_1.Graphics.DrawString(text, A_1.Font, new SolidBrush(A_1.ForeColor), A_1.Bounds, this.o_.0oooooO0O0_.);
			}
		}

		// Token: 0x06004164 RID: 16740 RVA: 0x001D8804 File Offset: 0x001D6A04
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_.0oooooO0O0_..LineAlignment = StringAlignment.Center;
			this.o_.0oooooO0O0_..Alignment = StringAlignment.Near;
			this.o_.0oooooO0O0_..FormatFlags = (this.o_.0oooooO0O0_..FormatFlags | StringFormatFlags.NoWrap);
		}

		// Token: 0x06004165 RID: 16741 RVA: 0x001D883A File Offset: 0x001D6A3A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O_O0.0.().ItemHeight = (int)Math.Ceiling((double)(this.O_O0.0.().Font.Size / 9f * 12f)) + this.O_O0.0.();
		}

		// Token: 0x04001A5D RID: 6749
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001A5E RID: 6750
		[CompilerGenerated]
		private System.Windows.Forms.ListBox <<EMPTY_NAME>>;

		// Token: 0x04001A5F RID: 6751
		private StringFormat <<EMPTY_NAME>>;

		// Token: 0x04001A60 RID: 6752
		internal int <<EMPTY_NAME>>;
	}
}
