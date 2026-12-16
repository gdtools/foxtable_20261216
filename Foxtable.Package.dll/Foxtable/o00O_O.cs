using System;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001D7 RID: 471
	internal class o00O_O
	{
		// Token: 0x060016ED RID: 5869 RVA: 0x00093C88 File Offset: 0x00091E88
		static o00O_O()
		{
			char[] array = "modnaR.metsyS".ToCharArray();
			Array.Reverse(array);
			o00O_O.oo0.0o0_0. = RuntimeHelpers.GetObjectValue(Activator.CreateInstance(Type.GetType(new string(array))));
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x00093CC0 File Offset: 0x00091EC0
		internal static int <<EMPTY_NAME>>()
		{
			return Conversions.ToInteger(NewLateBinding.LateGet(o00O_O.oo0.0o0_0., null, "Next", new object[0], null, null, null));
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x00093CE0 File Offset: 0x00091EE0
		internal static int <<EMPTY_NAME>>(int A_0, int A_1)
		{
			object[] array;
			bool[] array2;
			object value = NewLateBinding.LateGet(o00O_O.oo0.0o0_0., null, "Next", array = new object[]
			{
				A_0,
				A_1
			}, null, null, array2 = new bool[]
			{
				true,
				true
			});
			if (array2[0])
			{
				A_0 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
			}
			if (array2[1])
			{
				A_1 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
			}
			return Conversions.ToInteger(value);
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x00093D74 File Offset: 0x00091F74
		internal static int <<EMPTY_NAME>>(int A_0)
		{
			object[] array;
			bool[] array2;
			object value = NewLateBinding.LateGet(o00O_O.oo0.0o0_0., null, "Next", array = new object[]
			{
				A_0
			}, null, null, array2 = new bool[]
			{
				true
			});
			if (array2[0])
			{
				A_0 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
			}
			return Conversions.ToInteger(value);
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x00093DD8 File Offset: 0x00091FD8
		internal static double <<EMPTY_NAME>>()
		{
			return Conversions.ToDouble(NewLateBinding.LateGet(o00O_O.oo0.0o0_0., null, "NextDouble", new object[0], null, null, null));
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x00093DF8 File Offset: 0x00091FF8
		internal static string <<EMPTY_NAME>>(int A_0)
		{
			if (A_0 > 32)
			{
				A_0 = 32;
			}
			if (A_0 < 1)
			{
				A_0 = 1;
			}
			return Guid.NewGuid().ToString().Replace("-", "").Substring(0, A_0);
		}

		// Token: 0x0400091F RID: 2335
		private static object <<EMPTY_NAME>>;
	}
}
