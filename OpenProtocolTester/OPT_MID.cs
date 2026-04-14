using System;

namespace OpenProtocolTester
{
	// Token: 0x0200004B RID: 75
	internal enum OPT_MID
	{
		// Token: 0x040001F6 RID: 502
		CommunicationStart = 1,
		// Token: 0x040001F7 RID: 503
		CommunicationStartACK,
		// Token: 0x040001F8 RID: 504
		CommunicationStop,
		// Token: 0x040001F9 RID: 505
		CommunicationNAK,
		// Token: 0x040001FA RID: 506
		CommunicationACK,
		// Token: 0x040001FB RID: 507
		ApplicationDataRequest,
		// Token: 0x040001FC RID: 508
		ApplicationDataSubscribe = 8,
		// Token: 0x040001FD RID: 509
		ApplicationDataUnsubscribe,
		// Token: 0x040001FE RID: 510
		PSETIdDownloadRequest,
		// Token: 0x040001FF RID: 511
		PSETIdDownloadReply,
		// Token: 0x04000200 RID: 512
		PSETSelected = 15,
		// Token: 0x04000201 RID: 513
		SelectParameterSet = 18,
		// Token: 0x04000202 RID: 514
		JobIdDownloadRequest = 30,
		// Token: 0x04000203 RID: 515
		JobInformation = 35,
		// Token: 0x04000204 RID: 516
		SelectJob = 38,
		// Token: 0x04000205 RID: 517
		ToolDataRequest = 40,
		// Token: 0x04000206 RID: 518
		ToolDataReply,
		// Token: 0x04000207 RID: 519
		Alarm = 71,
		// Token: 0x04000208 RID: 520
		AlarmAcknowledged = 74,
		// Token: 0x04000209 RID: 521
		AcknowledgeAlarmOnController = 78,
		// Token: 0x0400020A RID: 522
		ReadTimeRequest = 80,
		// Token: 0x0400020B RID: 523
		SetTime = 82,
		// Token: 0x0400020C RID: 524
		IdentifierDownloadRequest = 150,
		// Token: 0x0400020D RID: 525
		ResetAllIdentifiers = 157,
		// Token: 0x0400020E RID: 526
		RelayFunction = 217,
		// Token: 0x0400020F RID: 527
		DigitalInData = 221,
		// Token: 0x04000210 RID: 528
		SetDigitalInputFunction = 224,
		// Token: 0x04000211 RID: 529
		ResetDigitalInputFunction,
		// Token: 0x04000212 RID: 530
		TraceCurveData = 900,
		// Token: 0x04000213 RID: 531
		TracePlotData,
		// Token: 0x04000214 RID: 532
		OperationResultOverallData = 1201,
		// Token: 0x04000215 RID: 533
		OperationResultObjectData,
		// Token: 0x04000216 RID: 534
		PSETUpload = 2500,
		// Token: 0x04000217 RID: 535
		PSETDownload,
		// Token: 0x04000218 RID: 536
		KeepAlive = 9999
	}
}
