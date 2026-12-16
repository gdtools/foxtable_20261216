using System;

namespace Foxtable
{
	// Token: 0x0200003E RID: 62
	public class Rand
	{
		// Token: 0x060000F9 RID: 249 RVA: 0x00005678 File Offset: 0x00003878
		public static int Next()
		{
			return Rand._Rand.Next();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00005684 File Offset: 0x00003884
		public static int Next(int MinValue, int MaxValue)
		{
			return Rand._Rand.Next(MinValue, MaxValue);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00005692 File Offset: 0x00003892
		public static int Next(int MaxValue)
		{
			return Rand._Rand.Next(MaxValue);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000569F File Offset: 0x0000389F
		public static double NextDouble()
		{
			return Rand._Rand.NextDouble();
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000056AC File Offset: 0x000038AC
		public static string NextString(int Length)
		{
			if (Length > 32)
			{
				Length = 32;
			}
			if (Length < 1)
			{
				Length = 1;
			}
			return Guid.NewGuid().ToString().Replace("-", "").Substring(0, Length);
		}

		// Token: 0x0400019F RID: 415
		private static Random _Rand = new Random((int)(DateTime.Now.Ticks & 2147483647L));
	}
}
