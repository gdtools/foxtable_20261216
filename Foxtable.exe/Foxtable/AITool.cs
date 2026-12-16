using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001E6 RID: 486
	public class AITool
	{
		// Token: 0x06001848 RID: 6216 RVA: 0x000AC85C File Offset: 0x000AAA5C
		public AITool()
		{
			this.Parameters = new List<AIParameter>();
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001849 RID: 6217 RVA: 0x000AC86F File Offset: 0x000AAA6F
		// (set) Token: 0x0600184A RID: 6218 RVA: 0x000AC877 File Offset: 0x000AAA77
		public string Name { get; set; }

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600184B RID: 6219 RVA: 0x000AC880 File Offset: 0x000AAA80
		// (set) Token: 0x0600184C RID: 6220 RVA: 0x000AC888 File Offset: 0x000AAA88
		public string Description { get; set; }

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600184D RID: 6221 RVA: 0x000AC891 File Offset: 0x000AAA91
		// (set) Token: 0x0600184E RID: 6222 RVA: 0x000AC899 File Offset: 0x000AAA99
		public List<AIParameter> Parameters { get; set; }

		// Token: 0x0600184F RID: 6223 RVA: 0x000AC8A4 File Offset: 0x000AAAA4
		public AIParameter AddParameter(string name, string type, string description, bool isRequired = false, string arrayItemType = "string", IEnumerable<object> enumValues = null)
		{
			AIParameter aiparameter = new AIParameter
			{
				Name = name,
				Type = type,
				Description = description,
				IsRequired = isRequired,
				ArrayItemType = arrayItemType,
				EnumValues = enumValues
			};
			this.Parameters.Add(aiparameter);
			return aiparameter;
		}

		// Token: 0x040009AE RID: 2478
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009AF RID: 2479
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009B0 RID: 2480
		[CompilerGenerated]
		private List<AIParameter> <<EMPTY_NAME>>;
	}
}
