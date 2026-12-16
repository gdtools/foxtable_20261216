using System;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200003F RID: 63
	[ComVisible(true)]
	public class Randjs
	{
		// Token: 0x060000FF RID: 255 RVA: 0x000056F4 File Offset: 0x000038F4
		public int Next(params object[] args)
		{
			int result;
			switch (args.Length)
			{
			case 0:
				result = Rand.Next();
				break;
			case 1:
				result = Rand.Next(Conversions.ToInteger(args[0]));
				break;
			case 2:
				result = Rand.Next(Conversions.ToInteger(args[0]), Conversions.ToInteger(args[1]));
				break;
			}
			return result;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00005748 File Offset: 0x00003948
		public double NextDouble()
		{
			return Rand.NextDouble();
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000574F File Offset: 0x0000394F
		public string NextString(int Length)
		{
			return Rand.NextString(Length);
		}
	}
}
