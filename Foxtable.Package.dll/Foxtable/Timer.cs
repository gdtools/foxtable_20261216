using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200031B RID: 795
	[o_00__("0658")]
	[ComVisible(true)]
	public class Timer
	{
		// Token: 0x06002B2D RID: 11053 RVA: 0x0012E7A4 File Offset: 0x0012C9A4
		public Timer()
		{
			this._timer = new Timer();
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06002B2E RID: 11054 RVA: 0x0012E7B7 File Offset: 0x0012C9B7
		// (set) Token: 0x06002B2F RID: 11055 RVA: 0x0012E7C0 File Offset: 0x0012C9C0
		private virtual Timer _timer
		{
			[CompilerGenerated]
			get
			{
				return this.Oo_.O0__0o0.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Mytimer_Tick);
				Timer oo_.O0__0o0. = this.Oo_.O0__0o0.;
				if (oo_.O0__0o0. != null)
				{
					oo_.O0__0o0..Tick -= value2;
				}
				this.Oo_.O0__0o0. = value;
				oo_.O0__0o0. = this.Oo_.O0__0o0.;
				if (oo_.O0__0o0. != null)
				{
					oo_.O0__0o0..Tick += value2;
				}
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06002B30 RID: 11056 RVA: 0x0012E803 File Offset: 0x0012CA03
		// (set) Token: 0x06002B31 RID: 11057 RVA: 0x0012E80B File Offset: 0x0012CA0B
		public object Tag
		{
			[CompilerGenerated]
			get
			{
				return this.Oo_.O0__0o0.;
			}
			[CompilerGenerated]
			set
			{
				this.Oo_.O0__0o0. = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06002B32 RID: 11058 RVA: 0x0012E819 File Offset: 0x0012CA19
		// (set) Token: 0x06002B33 RID: 11059 RVA: 0x0012E826 File Offset: 0x0012CA26
		public bool Enabled
		{
			get
			{
				return this._timer.Enabled;
			}
			set
			{
				this._timer.Enabled = value;
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06002B34 RID: 11060 RVA: 0x0012E834 File Offset: 0x0012CA34
		// (set) Token: 0x06002B35 RID: 11061 RVA: 0x0012E841 File Offset: 0x0012CA41
		public int Interval
		{
			get
			{
				return this._timer.Interval;
			}
			set
			{
				this._timer.Interval = value;
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06002B36 RID: 11062 RVA: 0x0012E84F File Offset: 0x0012CA4F
		// (set) Token: 0x06002B37 RID: 11063 RVA: 0x0012E857 File Offset: 0x0012CA57
		internal bool CanPause
		{
			get
			{
				return this.Oo_.O0__0o0.;
			}
			set
			{
				this.Oo_.O0__0o0. = true;
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06002B38 RID: 11064 RVA: 0x0012E860 File Offset: 0x0012CA60
		// (set) Token: 0x06002B39 RID: 11065 RVA: 0x0012E868 File Offset: 0x0012CA68
		public string Name
		{
			get
			{
				return this.Oo_.O0__0o0.;
			}
			internal set
			{
				this.Oo_.O0__0o0. = value;
			}
		}

		// Token: 0x06002B3A RID: 11066 RVA: 0x0012E871 File Offset: 0x0012CA71
		public void Dispose()
		{
			this._timer.Dispose();
		}

		// Token: 0x06002B3B RID: 11067 RVA: 0x0012E880 File Offset: 0x0012CA80
		private void Mytimer_Tick(object sender, EventArgs e)
		{
			if (!OO_00oOO.MyTimers.Pause)
			{
				Assembly o___.O_0OoO. = O00O0_oo_.O___.O_0OoO.;
				if (OO_00oOO.SystemReady && o___.O_0OoO. != null)
				{
					MethodInfo method = o___.O_0OoO..GetType("UserCode").GetMethod(this.Tag.ToString());
					try
					{
						if (method != null)
						{
							method.Invoke(null, null);
						}
					}
					catch (Exception innerException)
					{
						if (innerException.InnerException != null)
						{
							innerException = innerException.InnerException;
						}
						this.Enabled = false;
						O0_0_O__.o0OOo__._o.(innerException, "计划" + this.Name);
					}
				}
			}
		}

		// Token: 0x0400118C RID: 4492
		[CompilerGenerated]
		[AccessedThroughProperty("_timer")]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x0400118D RID: 4493
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400118E RID: 4494
		private string <<EMPTY_NAME>>;

		// Token: 0x0400118F RID: 4495
		[CompilerGenerated]
		private object <<EMPTY_NAME>>;
	}
}
