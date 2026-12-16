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
	// Token: 0x02000143 RID: 323
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class o__ : DropDownForm
	{
		// Token: 0x06000F62 RID: 3938 RVA: 0x00068867 File Offset: 0x00066A67
		public o__()
		{
			this.O0oO__o.OooOo.();
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00068878 File Offset: 0x00066A78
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

		// Token: 0x06000F64 RID: 3940 RVA: 0x000688B8 File Offset: 0x00066AB8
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

		// Token: 0x06000F65 RID: 3941 RVA: 0x0006899F File Offset: 0x00066B9F
		[CompilerGenerated]
		internal virtual DateEditMonthCalendar <<EMPTY_NAME>>()
		{
			return this.O0oO__o.OooOo.;
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x000689A8 File Offset: 0x00066BA8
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

		// Token: 0x06000F67 RID: 3943 RVA: 0x000689EB File Offset: 0x00066BEB
		private void <<EMPTY_NAME>>(object A_0, NullableDateTimeEventArgs A_1)
		{
			base.OwnerControl.Value = A_1.Date;
			base.OwnerControl.CloseDropDown();
		}

		// Token: 0x040005E3 RID: 1507
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040005E4 RID: 1508
		[CompilerGenerated]
		private DateEditMonthCalendar <<EMPTY_NAME>>;
	}
}
