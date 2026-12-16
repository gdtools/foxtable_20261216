using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200032A RID: 810
	[o_00__("0658")]
	[ComVisible(true)]
	public class Timer
	{
		// Token: 0x06002D4C RID: 11596 RVA: 0x0014DD14 File Offset: 0x0014BF14
		public Timer()
		{
			this._timer = new Timer();
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06002D4D RID: 11597 RVA: 0x0014DD27 File Offset: 0x0014BF27
		// (set) Token: 0x06002D4E RID: 11598 RVA: 0x0014DD30 File Offset: 0x0014BF30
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

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06002D4F RID: 11599 RVA: 0x0014DD73 File Offset: 0x0014BF73
		// (set) Token: 0x06002D50 RID: 11600 RVA: 0x0014DD7B File Offset: 0x0014BF7B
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

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06002D51 RID: 11601 RVA: 0x0014DD89 File Offset: 0x0014BF89
		// (set) Token: 0x06002D52 RID: 11602 RVA: 0x0014DD96 File Offset: 0x0014BF96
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

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06002D53 RID: 11603 RVA: 0x0014DDA4 File Offset: 0x0014BFA4
		// (set) Token: 0x06002D54 RID: 11604 RVA: 0x0014DDB1 File Offset: 0x0014BFB1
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

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06002D55 RID: 11605 RVA: 0x0014DDBF File Offset: 0x0014BFBF
		// (set) Token: 0x06002D56 RID: 11606 RVA: 0x0014DDC7 File Offset: 0x0014BFC7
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

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06002D57 RID: 11607 RVA: 0x0014DDD0 File Offset: 0x0014BFD0
		// (set) Token: 0x06002D58 RID: 11608 RVA: 0x0014DDD8 File Offset: 0x0014BFD8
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

		// Token: 0x06002D59 RID: 11609 RVA: 0x0014DDE1 File Offset: 0x0014BFE1
		public void Dispose()
		{
			this._timer.Dispose();
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x0014DDF0 File Offset: 0x0014BFF0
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

		// Token: 0x0400125C RID: 4700
		[AccessedThroughProperty("_timer")]
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x0400125D RID: 4701
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400125E RID: 4702
		private string <<EMPTY_NAME>>;

		// Token: 0x0400125F RID: 4703
		[CompilerGenerated]
		private object <<EMPTY_NAME>>;
	}
}
