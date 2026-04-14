using System;

namespace OpenProtocolTester
{
	// Token: 0x0200004D RID: 77
	internal enum OPT_DigitalInputFunction
	{
		// Token: 0x0400021D RID: 541
		StartTightening = 1,
		// Token: 0x0400021E RID: 542
		StartLoosening = 3,
		// Token: 0x0400021F RID: 543
		StopOperation = 5,
		// Token: 0x04000220 RID: 544
		Reset,
		// Token: 0x04000221 RID: 545
		DisableCommunication,
		// Token: 0x04000222 RID: 546
		DisableTool,
		// Token: 0x04000223 RID: 547
		InitializeTool,
		// Token: 0x04000224 RID: 548
		DisconnectTool,
		// Token: 0x04000225 RID: 549
		ClearEvent,
		// Token: 0x04000226 RID: 550
		ClearAllEvents,
		// Token: 0x04000227 RID: 551
		StartBatchSequence = 21,
		// Token: 0x04000228 RID: 552
		AbortBatchSequence,
		// Token: 0x04000229 RID: 553
		IncrementBatch,
		// Token: 0x0400022A RID: 554
		DecrementBatch,
		// Token: 0x0400022B RID: 555
		ResetBatch,
		// Token: 0x0400022C RID: 556
		BSEQInputPin1,
		// Token: 0x0400022D RID: 557
		BSEQInputPin2,
		// Token: 0x0400022E RID: 558
		BSEQInputPin3,
		// Token: 0x0400022F RID: 559
		BSEQInputPin4,
		// Token: 0x04000230 RID: 560
		BSEQInputPin5,
		// Token: 0x04000231 RID: 561
		BSEQInputPin6,
		// Token: 0x04000232 RID: 562
		BSEQInputPin7,
		// Token: 0x04000233 RID: 563
		BSEQInputPin8,
		// Token: 0x04000234 RID: 564
		BSEQInputPin9,
		// Token: 0x04000235 RID: 565
		BSEQInputPin10,
		// Token: 0x04000236 RID: 566
		BSEQInputPin11,
		// Token: 0x04000237 RID: 567
		BSEQInputPin12,
		// Token: 0x04000238 RID: 568
		Standby,
		// Token: 0x04000239 RID: 569
		Reboot,
		// Token: 0x0400023A RID: 570
		IncrementBatchSequence,
		// Token: 0x0400023B RID: 571
		DecrementBatchSequence
	}
}
