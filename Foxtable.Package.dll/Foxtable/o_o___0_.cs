using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x020001D3 RID: 467
	[DefaultMember("Item")]
	[ComVisible(true)]
	public class o_o___0_
	{
		// Token: 0x060015E4 RID: 5604 RVA: 0x000911D9 File Offset: 0x0008F3D9
		public o_o___0_(Assembly A_0, string A_1)
		{
			this.O_.O0O0O. = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
			this.O_.O0O0O. = A_0;
			this.O_.O0O0O. = A_1;
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x00091200 File Offset: 0x0008F400
		private Type <<EMPTY_NAME>>(string A_0)
		{
			Type result;
			if (this.O_.O0O0O..ContainsKey(A_0))
			{
				result = this.O_.O0O0O.[A_0];
			}
			else
			{
				A_0.ToLower();
				Type type = this.O_.O0O0O..GetType(this.O_.O0O0O. + "." + A_0, false, true);
				if (type != null)
				{
					this.O_.O0O0O..Add(A_0, type);
					result = type;
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x0009126C File Offset: 0x0008F46C
		public object <<EMPTY_NAME>>(string A_0)
		{
			Type type = this.O_.O0O0O.(A_0);
			object result;
			if (type != null)
			{
				if (type.IsClass || (type.IsValueType && !type.IsEnum && !type.IsPrimitive))
				{
					try
					{
						return Activator.CreateInstance(type);
					}
					catch (Exception ex)
					{
						return null;
					}
				}
				result = new DyncMemberAccessor(type);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x000912DC File Offset: 0x0008F4DC
		public IEnumerator <<EMPTY_NAME>>()
		{
			return Enumerable.Empty<object>().GetEnumerator();
		}

		// Token: 0x0400090F RID: 2319
		private string <<EMPTY_NAME>>;

		// Token: 0x04000910 RID: 2320
		private readonly Assembly <<EMPTY_NAME>>;

		// Token: 0x04000911 RID: 2321
		private readonly Dictionary<string, Type> <<EMPTY_NAME>>;
	}
}
