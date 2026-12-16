using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000150 RID: 336
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class o__ : DropDownForm
	{
		// Token: 0x06001068 RID: 4200 RVA: 0x0007DC9B File Offset: 0x0007BE9B
		public o__()
		{
			this.O0oO__o.OooOo.();
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x0007DCAC File Offset: 0x0007BEAC
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O0oO__o.OooOo. != null)
				{
					this.O0oO__o.OooOo..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x0007DCEC File Offset: 0x0007BEEC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0oO__o.OooOo.(new DateEditMonthCalendar());
			base.SuspendLayout();
			this.O0oO__o.OooOo.().ClearText = "清空（&C）";
			this.O0oO__o.OooOo.().Font = new Font("Tahoma", 8f);
			this.O0oO__o.OooOo.().RightToLeft = RightToLeft.Inherit;
			this.O0oO__o.OooOo.().ShowClearButton = false;
			this.O0oO__o.OooOo.().ShowTodayCircle = false;
			this.O0oO__o.OooOo.().TodayText = "今日（&T）";
			this.O0oO__o.OooOo.().VisualStyleBaseStyle = VisualStyle.Office2010Blue;
			base.AutoScaleDimensions = new SizeF(9f, 18f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(296, 292);
			base.Controls.Add(this.O0oO__o.OooOo.());
			base.Name = "oI1I_.O.";
			this.Text = "DropCalendar";
			base.ResumeLayout(false);
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x0007DDD3 File Offset: 0x0007BFD3
		[CompilerGenerated]
		internal virtual DateEditMonthCalendar <<EMPTY_NAME>>()
		{
			return this.O0oO__o.OooOo.;
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x0007DDDC File Offset: 0x0007BFDC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(DateEditMonthCalendar A_0)
		{
			NullableDateTimeEventHandler value = new NullableDateTimeEventHandler(this.O0oO__o.OooOo.);
			DateEditMonthCalendar o0oO__o.OooOo. = this.O0oO__o.OooOo.;
			if (o0oO__o.OooOo. != null)
			{
				o0oO__o.OooOo..DateValueSelected -= value;
			}
			this.O0oO__o.OooOo. = A_0;
			o0oO__o.OooOo. = this.O0oO__o.OooOo.;
			if (o0oO__o.OooOo. != null)
			{
				o0oO__o.OooOo..DateValueSelected += value;
			}
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x0007DE1F File Offset: 0x0007C01F
		private void <<EMPTY_NAME>>(object A_0, NullableDateTimeEventArgs A_1)
		{
			base.OwnerControl.Value = A_1.Date;
			base.OwnerControl.CloseDropDown();
		}

		// Token: 0x04000657 RID: 1623
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000658 RID: 1624
		[CompilerGenerated]
		private DateEditMonthCalendar <<EMPTY_NAME>>;
	}
}
