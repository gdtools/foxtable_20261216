using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x020001E3 RID: 483
	[ComVisible(true)]
	public class DyncMemberAccessor
	{
		// Token: 0x06001839 RID: 6201 RVA: 0x000AC031 File Offset: 0x000AA231
		public DyncMemberAccessor(Type A_0)
		{
			this.oOO.0. = A_0;
		}

		// Token: 0x170004E7 RID: 1255
		public object this[string A_0]
		{
			get
			{
				object result;
				if (this.oOO.0..IsEnum)
				{
					result = Enum.Parse(this.oOO.0., A_0, true);
				}
				else
				{
					PropertyInfo property = this.oOO.0..GetProperty(A_0, BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public);
					if (property != null)
					{
						result = property.GetValue(null);
					}
					else
					{
						FieldInfo field = this.oOO.0..GetField(A_0, BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public);
						if (field != null)
						{
							result = field.GetValue(null);
						}
						else
						{
							result = null;
						}
					}
				}
				return result;
			}
		}

		// Token: 0x040009AA RID: 2474
		private readonly Type <<EMPTY_NAME>>;

		// Token: 0x040009AB RID: 2475
		private const BindingFlags <<EMPTY_NAME>> = BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public;
	}
}
