
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AddDatasetLabelToDatasetResponseBody? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetLabel? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentModelSelection? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomProviderModelSelection? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInProviderModelSelection? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentModelSelectionDiscriminator? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentModelSelectionDiscriminatorProviderType? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentSessionConflictError? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentSessionConflictErrorCode? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentSessionData? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentSessionSummary? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateSessionsRequestBody? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SessionAnnotationData>? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationData? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateSessionsResponseBody? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.InsertedSessionAnnotation>? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InsertedSessionAnnotation? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateSpanDocumentsRequestBody? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SpanDocumentAnnotationData>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanDocumentAnnotationData? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateSpanDocumentsResponseBody? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.InsertedSpanDocumentAnnotation>? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InsertedSpanDocumentAnnotation? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateSpansRequestBody? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SpanAnnotationData>? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationData? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateSpansResponseBody? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.InsertedSpanAnnotation>? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InsertedSpanAnnotation? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateTracesRequestBody? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.TraceAnnotationData>? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationData? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateTracesResponseBody? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.InsertedTraceAnnotation>? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InsertedTraceAnnotation? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationConfigEvent? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationConfigEventType? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationConfigEventAction? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor14? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserActor? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SystemApiKeyActor? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SystemActor? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationConfigEventActorDiscriminator? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationConfigEventActorDiscriminatorType? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationConfigEventData? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationConfig? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CategoricalAnnotationConfig? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ContinuousAnnotationConfig? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.FreeformAnnotationConfig? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationConfigEventDataAnnotationConfigDiscriminator? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationConfigEventDataAnnotationConfigDiscriminatorType? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationResult? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnonymousUser? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ApiKey? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ApiKeyData? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ApiKeyUser? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AppContext? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssignAnnotationConfigToProjectResponseBody? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data8? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssignAnnotationConfigToProjectResponseBodyDataDiscriminator? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssignAnnotationConfigToProjectResponseBodyDataDiscriminatorType? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssistantMessageMetadataUsage? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssistantMessageMetadataUsageTokens? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssistantMessageMetadataUsageCacheTokenDetails? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInEvaluatorDefinition? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem3>? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem3? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CategoricalAnnotationConfigData? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ContinuousAnnotationConfigData? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.FreeformAnnotationConfigData? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminator? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInModelProvider? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ModelProvider? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OptimizationDirection? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.CategoricalAnnotationValue>? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CategoricalAnnotationValue? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletion? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatCompletionChoice>? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionChoice? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionUsage? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionMessage? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionErrorDetail? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionErrorResponse? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionRequestMessage? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionRequestMessageRole? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.IList<global::Phoenix.ChatCompletionTextPart>>? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatCompletionTextPart>? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionTextPart? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionStreamOptions? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionUsagePromptTokensDetails? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatContext? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectUIContext? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceUIContext? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionUIContext? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptUIContext? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionUIContext? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanUIContext? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundUIContext? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorUIContext? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LlmEvaluatorUIContext? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetUIContext? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GraphQLContext? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.WebAccessContext? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubagentsContext? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatContextDiscriminator? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatContextDiscriminatorType? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatRequestBody? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatContext>? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatRequestBodyEditPermission? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixUIMessage? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesToolOutputAvailablePart? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesToolOutputErrorPart? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesDynamicToolOutputAvailablePart? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesDynamicToolOutputErrorPart? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ToolApproval>? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApproval? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatRequestCredential>? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatRequestCredential? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChoiceScoring? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CloneDecisionRequestBody? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CloneDecisionResponseBody? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Decision? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ClonePromptRequestBody? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ClonePromptResponseBody? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Prompt? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorDefinition? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LanguageName? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InputMapping? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem>? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminator? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminatorType? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersion? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersionRequest? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem5>? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem5? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminator? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminatorType? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersionsResponseBody? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.CodeEvaluatorVersion>? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CompactAgentSessionRequestBody? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CompactAgentSessionResponseBody? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAgentSessionRequestBody? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAgentSessionResponseBody? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatedAgentSession? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigData? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigDataDiscriminator? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigDataDiscriminatorType? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigResponseBody? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data5? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigResponseBodyDataDiscriminator? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigResponseBodyDataDiscriminatorType? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateApiKeyRequestBody? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateApiKeyResponseBody? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatedApiKey? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateChatCompletionRequestBody? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatCompletionRequestMessage>? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.IList<string>>? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateCodeEvaluatorRequest? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem4>? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem4? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminator? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminatorType? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetEvaluatorRequest? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item3>? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsVariant1Item3? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetLabelRequestBody? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetLabelResponseBody? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetSplitRequestBody? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetSplitResponseBody? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetSplit? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionEvaluatorRequest? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecisionInput? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScoringConfig? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionRequestBody? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionData? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionData? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionVersionTagData>? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTagData? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionResponseBody? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersion? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionVersionRequestBody? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionVersionResponseBody? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionVersionTagResponseBody? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTag? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentRequestBody? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentResponseBody? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Experiment? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentRunRequestBody? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentRunResponseBody? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentRunResponseBodyData? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateLLMEvaluatorRequest? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPromptInput? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.CategoricalAnnotationConfigData>? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateProjectEvaluatorRequest? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluationTarget? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateProjectRequestBody? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateProjectResponseBody? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Project? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptRequestBody? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptData? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionData? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PromptVersionTagData>? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTagData? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptResponseBody? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersion? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptVersionRequestBody? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptVersionResponseBody? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptVersionTagResponseBody? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTag? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSessionNoteRequestBody? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionNoteData? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSessionNoteResponseBody? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSpanNoteRequestBody? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanNoteData? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSpanNoteResponseBody? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSpansRequestBody? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Span>? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Span? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSpansResponseBody? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateTraceNoteRequestBody? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceNoteData? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateTraceNoteResponseBody? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserRequestBody? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.User2? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUserData? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2UserData? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUserData? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserRequestBodyUserDiscriminator? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserRequestBodyUserDiscriminatorAuthMethod? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserResponseBody? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data2? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUser? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2User? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUser? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserResponseBodyDataDiscriminator? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserResponseBodyDataDiscriminatorAuthMethod? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatedCodeEvaluatorVersion? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatedCodeEvaluatorVersionResponseBody? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProvider? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderSdk? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderEvent? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderEventType? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderEventAction? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor19? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderEventActorDiscriminator? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderEventActorDiscriminatorType? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderEventData? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataUIPart? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Dataset? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluator? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorEvaluatorType? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item>? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsVariant1Item? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminator? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorEvent? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorEventType? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorEventAction? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor15? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorEventActorDiscriminator? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorEventActorDiscriminatorType? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorEventData? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.NamedParentReference? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorResponseBody? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorsResponseBody? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetEvaluator>? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvent? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEventType? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEventAction? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor2? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEventActorDiscriminator? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEventActorDiscriminatorType? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEventData? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetExample? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetExampleSource? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetVersion? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetVersionEvent? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor12? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetVersionEventActorDiscriminator? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetVersionEventActorDiscriminatorType? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetVersionEventData? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetWithExampleCount? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionChoiceOption? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionChoiceQuestion? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionChoiceOption>? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecision? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Selector2? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionSelector? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LatestDecisionVersionSelector? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminator? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDefinition? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem6>? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem6? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminator? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminatorType? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvent? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEventType? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEventAction? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor4? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEventActorDiscriminator? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEventActorDiscriminatorType? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEventData? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionJsonState? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionLabel? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionLabelData? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionLabelResponseBody? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionLabelsResponseBody? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionLabel>? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionPredicateCriteria? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionPredicateQuestion? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScaleLevel? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScaleQuestion? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionScaleLevel>? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Questions? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PredicateScoring? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ScaleScoring? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScoringConfigQuestionsDiscriminator? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionTextState? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTemplateFormat? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.State? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionStateDiscriminator? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionStateDiscriminatorType? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.QuestionsItem>? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.QuestionsItem? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionQuestionDiscriminator? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionQuestionDiscriminatorType? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.State2? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataStateDiscriminator? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataStateDiscriminatorType? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.QuestionsItem2>? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.QuestionsItem2? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataQuestionDiscriminator? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataQuestionDiscriminatorType? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionEvent? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor13? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionEventActorDiscriminator? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionEventActorDiscriminatorType? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionEventData? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTagEvent? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTagEventType? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTagEventAction? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor18? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTagEventActorDiscriminator? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTagEventActorDiscriminatorType? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTagEventData? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ParentReference? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteAnnotationConfigResponseBody? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data6? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteAnnotationConfigResponseBodyDataDiscriminator? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteAnnotationConfigResponseBodyDataDiscriminatorType? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteSessionsRequestBody? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DynamicToolApprovalRequestedPart? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<global::Phoenix.ToolApprovalRequested, global::Phoenix.ToolApprovalResponded>? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApprovalRequested? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApprovalResponded? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DynamicToolApprovalRespondedPart? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DynamicToolInputAvailablePart? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DynamicToolOutputDeniedPart? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionResponseBody? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data3? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorDefinition? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminator? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionsResponseBody? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem2>? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem2? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminator? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorEvent? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorEventType? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorEventAction? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor5? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorEventActorDiscriminator? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorEventActorDiscriminatorType? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorEventData? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Evaluator? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorEventDataEvaluatorDiscriminator? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorEventDataEvaluatorDiscriminatorType? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentEvaluationResult? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentEvent? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentEventType? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentEventAction? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor6? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentEventActorDiscriminator? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentEventActorDiscriminatorType? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentEventData? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentRun? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentTag? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.FileUIPart? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAgentSessionResponseBody? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAllUserApiKeysResponseBody? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.UserApiKey>? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserApiKey? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigResponseBody? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data4? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigResponseBodyDataDiscriminator? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigResponseBodyDataDiscriminatorType? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigsResponseBody? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem3>? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem3? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigsResponseBodyDataItemDiscriminator? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigsResponseBodyDataItemDiscriminatorType? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetApiKeysResponseBody? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ApiKey>? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetCustomModelProvidersResponseBody? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.CustomModelProvider>? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDatasetLabelResponseBody? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDatasetLabelsResponseBody? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetLabel>? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDatasetResponseBody? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionLabelsResponseBody? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionResponseBody? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionVersionResponseBody? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionVersionTagsResponseBody? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionVersionTag>? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionVersionsResponseBody? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionVersion>? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionsResponseBody? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Decision>? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetExperimentResponseBody? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetIncompleteEvaluationsResponseBody? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.IncompleteExperimentEvaluation>? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.IncompleteExperimentEvaluation? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetIncompleteExperimentRunsResponseBody? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.IncompleteExperimentRun>? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.IncompleteExperimentRun? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetModelProvidersResponseBody? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.BuiltInModelProvider>? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectAnnotationConfigsResponseBody? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem4>? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem4? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectAnnotationConfigsResponseBodyDataItemDiscriminator? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectAnnotationConfigsResponseBodyDataItemDiscriminatorType? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectResponseBody? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectsResponseBody? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Project>? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetPromptResponseBody? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetPromptVersionTagsResponseBody? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PromptVersionTag>? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetPromptVersionsResponseBody? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PromptVersion>? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetPromptsResponseBody? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Prompt>? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSessionResponseBody? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionData? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSessionsResponseBody? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SessionData>? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSpanResponseBody? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetTracesResponseBody? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.TraceData>? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceData? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetUsersResponseBody? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem>? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetUsersResponseBodyDataItemDiscriminator? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetUsersResponseBodyDataItemDiscriminatorAuthMethod? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetViewerResponseBody? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetViewerResponseBodyDataDiscriminator? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetViewerResponseBodyDataDiscriminatorAuthMethod? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.HTTPValidationError? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ValidationError>? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ValidationError? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<int>? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUserRole? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUserDataRole? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPrompt? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Selector? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionSelector? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LatestPromptVersionSelector? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPromptSelectorDiscriminator? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyAssistantMessageMetadata? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TurnTraceContext? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyAssistantMetadataUIMessage? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyAssistantMetadataUIMessageRole? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TextUIPart? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ReasoningUIPart? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesToolInputStreamingPart? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolInputAvailablePart? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesToolOutputAvailablePart? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesToolOutputErrorPart? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApprovalRequestedPart? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApprovalRespondedPart? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolOutputDeniedPart? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesDynamicToolInputStreamingPart? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesDynamicToolOutputAvailablePart? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesDynamicToolOutputErrorPart? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SourceUrlUIPart? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SourceDocumentUIPart? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.StepStartUIPart? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRegenerateMessage? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.LegacyAssistantMetadataUIMessage>? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRegenerateMessageEditPermission? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRequest? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatSubmitMessage? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRequestDiscriminator? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRequestDiscriminatorTrigger? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatSubmitMessageEditPermission? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListAgentSessionMessagesResponseBody? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PhoenixUIMessage>? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListAgentSessionsResponseBody? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.AgentSessionSummary>? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetExamplesData? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetExample>? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetExamplesResponseBody? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetLabelsForDatasetResponseBody? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetSplitsResponseBody? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetSplit>? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetVersionsResponseBody? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetVersion>? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetsResponseBody? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Dataset>? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListExperimentRunsResponseBody? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ExperimentRun>? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListExperimentTagsResponseBody? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ExperimentTag>? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListExperimentsResponseBody? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Experiment>? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUserRole? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUserDataRole? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.MessageMetadata? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixVariant1? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixAssistantMessageMetadata? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixUserMessageMetadata? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.MessageMetadataPhoenixVariant1Discriminator? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.MessageMetadataPhoenixVariant1DiscriminatorType? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAIMessageMetadata? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2UserRole? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2UserDataRole? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpAnyValue? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpArrayValue? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<double?, global::Phoenix.OtlpDoubleValue?, string>? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpDoubleValue? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<int?, string>? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OtlpAnyValue>? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpEvent? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OtlpKeyValue>? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpKeyValue? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<long?, string>? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpKind? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpSpan? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OtlpEvent>? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<global::Phoenix.OtlpKind?, int?>? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpStatus? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpSpansResponseBody? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OtlpSpan>? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchAgentSessionRequestBody? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchAgentSessionResponseBody? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchCodeEvaluatorRequest? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem2>? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem2? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminator? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminatorType? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDatasetEvaluatorRequest? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item2>? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsVariant1Item2? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionEvaluatorRequest? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionLabelRequestBody? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionRequestBody? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionResponseBody? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchLLMEvaluatorRequest? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchProjectEvaluatorRequest? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchPromptRequestBody? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchPromptResponseBody? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixUIMessageRole? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesToolInputStreamingPart? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesDynamicToolInputStreamingPart? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UIContexts? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixUserMessageMetadataEditPermission? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundBuiltinModelUIContext? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundCustomProviderModelUIContext? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorTaskUIContext? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorTaskUIContextEvaluatorKind? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorUIContext? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorUIContextKind? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundExperimentScaffoldUIContext? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContext? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ModelVariant1? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextModelVariant1Discriminator? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextModelVariant1DiscriminatorType? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TaskVariant1? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundPromptTaskUIContext? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextTaskVariant1Discriminator? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundUIContextTaskKind? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PlaygroundInstanceUIContext>? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PlaygroundEvaluatorUIContext>? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluator? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorEvaluatorType? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorEvent? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorEventType? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorEventAction? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor16? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorEventActorDiscriminator? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorEventActorDiscriminatorType? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorEventData? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorResponseBody? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorsResponseBody? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ProjectEvaluator>? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvent? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEventType? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEventAction? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor3? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEventActorDiscriminator? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEventActorDiscriminatorType? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEventData? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectRetentionPolicyData? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicInvocationParameters? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicInvocationParametersContent? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicOutputConfig? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Thinking? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigDisabled? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigEnabled? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigAdaptive? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicInvocationParametersContentThinkingDiscriminator? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicInvocationParametersContentThinkingDiscriminatorType? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicOutputConfigEffort? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigAdaptiveDisplay? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigEnabledDisplay? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAwsInvocationParameters? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAwsInvocationParametersContent? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAzureOpenAIInvocationParameters? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAzureOpenAIInvocationParametersContent? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAzureOpenAIInvocationParametersContentReasoningEffort? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptCerebrasInvocationParameters? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptCerebrasInvocationParametersContent? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptCerebrasInvocationParametersContentReasoningEffort? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptChatTemplate? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PromptMessage>? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMessage? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptDeepSeekInvocationParameters? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptDeepSeekInvocationParametersContent? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptDeepSeekInvocationParametersContentReasoningEffort? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptEvent? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptEventType? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptEventAction? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptEventActorDiscriminator? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptEventActorDiscriminatorType? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptEventData? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptFireworksInvocationParameters? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptFireworksInvocationParametersContent? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptFireworksInvocationParametersContentReasoningEffort? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGoogleInvocationParameters? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGoogleInvocationParametersContent? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGoogleThinkingConfig? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGoogleThinkingConfigThinkingLevel? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGroqInvocationParameters? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGroqInvocationParametersContent? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGroqInvocationParametersContentReasoningEffort? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMessageRole? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.IList<global::Phoenix.ContentVariant2Item>>? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ContentVariant2Item>? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ContentVariant2Item? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TextContentPart? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolCallContentPart? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolResultContentPart? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMessageContentVariant2ItemDiscriminator? Type677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMessageContentVariant2ItemDiscriminatorType? Type678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMetaInvocationParameters? Type679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMetaInvocationParametersContent? Type680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMetaInvocationParametersContentReasoningEffort? Type681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMoonshotInvocationParameters? Type682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMoonshotInvocationParametersContent? Type683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMoonshotInvocationParametersContentReasoningEffort? Type684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOllamaInvocationParameters? Type685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOllamaInvocationParametersContent? Type686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOllamaInvocationParametersContentReasoningEffort? Type687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOpenAIInvocationParameters? Type688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOpenAIInvocationParametersContent? Type689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOpenAIInvocationParametersContentReasoningEffort? Type690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptPerplexityInvocationParameters? Type691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptPerplexityInvocationParametersContent? Type692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptPerplexityInvocationParametersContentReasoningEffort? Type693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptResponseFormatJSONSchema? Type694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptResponseFormatJSONSchemaDefinition? Type695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptStringTemplate? Type696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTemplateType? Type697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTogetherInvocationParameters? Type698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTogetherInvocationParametersContent? Type699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTogetherInvocationParametersContentReasoningEffort? Type700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolChoiceNone? Type701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolChoiceOneOrMore? Type702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolChoiceSpecificFunctionTool? Type703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolChoiceZeroOrMore? Type704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolFunction? Type705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolFunctionDefinition? Type706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolRaw? Type707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTools? Type708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ToolsItem>? Type709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolsItem? Type710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolsToolDiscriminator? Type711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolsToolDiscriminatorType? Type712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolChoice? Type713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolsToolChoiceDiscriminator? Type714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolsToolChoiceDiscriminatorType? Type715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Template? Type716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTemplateDiscriminator? Type717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTemplateDiscriminatorType? Type718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InvocationParameters? Type719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptXAIInvocationParameters? Type720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptZAIInvocationParameters? Type721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionInvocationParametersDiscriminator? Type722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionInvocationParametersDiscriminatorType? Type723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ResponseFormatVariant1? Type724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionResponseFormatVariant1Discriminator? Type725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionResponseFormatVariant1DiscriminatorType? Type726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Template2? Type727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataTemplateDiscriminator? Type728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataTemplateDiscriminatorType? Type729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InvocationParameters2? Type730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataInvocationParametersDiscriminator? Type731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataInvocationParametersDiscriminatorType? Type732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ResponseFormatVariant12? Type733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataResponseFormatVariant1Discriminator? Type734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataResponseFormatVariant1DiscriminatorType? Type735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionEvent? Type736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor10? Type737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionEventActorDiscriminator? Type738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionEventActorDiscriminatorType? Type739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionEventData? Type740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTagEvent? Type741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTagEventType? Type742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTagEventAction? Type743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor17? Type744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTagEventActorDiscriminator? Type745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTagEventActorDiscriminatorType? Type746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTagEventData? Type747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptXAIInvocationParametersContent? Type748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptXAIInvocationParametersContentReasoningEffort? Type749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptZAIInvocationParametersContent? Type750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptZAIInvocationParametersContentReasoningEffort? Type751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ReasoningUIPartState? Type752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ResponseBodyUpsertOrDeleteSecretsResult? Type753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertOrDeleteSecretsResult? Type754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfig? Type755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfigEvent? Type756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfigEventType? Type757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfigEventAction? Type758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor11? Type759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfigEventActorDiscriminator? Type760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfigEventActorDiscriminatorType? Type761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfigEventData? Type762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfigsResponseBody? Type763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SandboxConfig>? Type764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SecretKeyValue? Type765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotation? Type766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationSource? Type767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationAnnotatorKind? Type768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationDataAnnotatorKind? Type769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationsResponseBody? Type770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SessionAnnotation>? Type771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SessionTraceData>? Type772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionTraceData? Type773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetDatasetLabelsForDatasetResponseBody? Type774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetDatasetLabelsRequestBody? Type775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetDecisionLabelsRequestBody? Type776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetExperimentTagRequestBody? Type777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetExperimentTagResponseBody? Type778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectAnnotationConfigsRequestBody? Type779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectAnnotationConfigsResponseBody? Type780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem5>? Type781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem5? Type782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectAnnotationConfigsResponseBodyDataItemDiscriminator? Type783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectAnnotationConfigsResponseBodyDataItemDiscriminatorType? Type784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectRetentionPolicyRequestBody? Type785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectRetentionPolicyResponseBody? Type786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanContext? Type787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SpanEvent>? Type788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanEvent? Type789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotation? Type790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationSource? Type791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationAnnotatorKind? Type792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationDataAnnotatorKind? Type793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationsResponseBody? Type794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SpanAnnotation>? Type795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanDocumentAnnotationDataAnnotatorKind? Type796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpansResponseBody? Type797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubmitAgentSessionToolApprovalsRequestBody? Type798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubmitAgentSessionToolApprovalsResponseBody? Type799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubmitAgentSessionToolOutputsRequestBody? Type800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubmitAgentSessionToolOutputsResponseBody? Type801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SystemApiKeyEvent? Type802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SystemApiKeyEventType? Type803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SystemApiKeyEventAction? Type804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor9? Type805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SystemApiKeyEventActorDiscriminator? Type806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SystemApiKeyEventActorDiscriminatorType? Type807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SystemApiKeyEventData? Type808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TextUIPartState? Type809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolCallFunction? Type810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolCallContentPartToolCallDiscriminator? Type811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolCallContentPartToolCallDiscriminatorType? Type812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<bool?, int?, double?, string, object, global::System.Collections.Generic.IList<object>>? Type813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotation? Type814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationSource? Type815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationAnnotatorKind? Type816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationDataAnnotatorKind? Type817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationsResponseBody? Type818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.TraceAnnotation>? Type819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.TraceSpanData>? Type820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceSpanData? Type821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TransferTracesData? Type822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TransferTracesRequestBody? Type823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TransferTracesResponseBody? Type824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateAnnotationConfigResponseBody? Type825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data7? Type826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateAnnotationConfigResponseBodyDataDiscriminator? Type827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateAnnotationConfigResponseBodyDataDiscriminatorType? Type828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateDatasetLabelRequestBody? Type829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateDatasetLabelResponseBody? Type830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateDatasetSplitRequestBody? Type831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateDatasetSplitResponseBody? Type832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateExperimentRequestBody? Type833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateExperimentResponseBody? Type834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateProjectRequestBody? Type835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateProjectResponseBody? Type836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetData? Type837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetResponseBody? Type838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertExperimentEvaluationRequestBody? Type839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertExperimentEvaluationRequestBodyAnnotatorKind? Type840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertExperimentEvaluationResponseBody? Type841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertExperimentEvaluationResponseBodyData? Type842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertOrDeleteSecretsRequest? Type843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SecretKeyValue>? Type844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserApiKeyEvent? Type845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserApiKeyEventType? Type846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserApiKeyEventAction? Type847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor7? Type848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserApiKeyEventActorDiscriminator? Type849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserApiKeyEventActorDiscriminatorType? Type850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserApiKeyEventData? Type851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserEvent? Type852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserEventType? Type853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserEventAction? Type854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor20? Type855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserEventActorDiscriminator? Type856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserEventActorDiscriminatorType? Type857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserEventData? Type858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.User? Type859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserEventDataUserDiscriminator? Type860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserEventDataUserDiscriminatorAuthMethod? Type861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.AnyOf<string, int?>>? Type862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, int?>? Type863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.WebhookTestEvent? Type864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Actor8? Type865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.WebhookTestEventActorDiscriminator? Type866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.WebhookTestEventActorDiscriminatorType? Type867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.WebhookTestEventData? Type868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentErrorChunk? Type869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentErrorData? Type870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BindingCounts? Type871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixToolCallCallbackProviderMetadata? Type872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixToolCallCallbackProviderMetadataToolExecutionEnvironment? Type873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixToolCallProviderMetadata? Type874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixToolCallProviderMetadataToolExecutionEnvironment? Type875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProblemDetail? Type876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ProblemFieldError>? Type877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProblemFieldError? Type878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionSummaryChunk? Type879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TranscriptPersistedChunk? Type880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TranscriptPersistedData? Type881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetRequest? Type882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetRequestAction? Type883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OneOf<string, global::System.Collections.Generic.IList<string>>?>? Type884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OneOf<string, global::System.Collections.Generic.IList<string>>? Type885 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetRequest2? Type886 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type887 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateEvaluatorRequest? Type888 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateEvaluatorRequestDiscriminator? Type889 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateEvaluatorRequestDiscriminatorType? Type890 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchEvaluatorRequest? Type891 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchEvaluatorRequestDiscriminator? Type892 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchEvaluatorRequestDiscriminatorType? Type893 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteSpanAnnotationsAnnotatorKind? Type894 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteTraceAnnotationsAnnotatorKind? Type895 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteSessionAnnotationsAnnotatorKind? Type896 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetEvaluatorsType? Type897 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListProjectTracesSort? Type898 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListProjectTracesOrder? Type899 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanSearchSort? Type900 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanSearchOrder? Type901 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSpansSort? Type902 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSpansOrder? Type903 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetModelProvidersModelType? Type904 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListProjectSessionsOrder? Type905 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.ProjectEvent, global::Phoenix.ProjectCreatedRequest2>? Type906 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectCreatedRequest2? Type907 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.ProjectEvent, global::Phoenix.ProjectUpdatedRequest2>? Type908 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectUpdatedRequest2? Type909 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.ProjectEvent, global::Phoenix.ProjectDeletedRequest2>? Type910 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectDeletedRequest2? Type911 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DatasetEvent, global::Phoenix.DatasetCreatedRequest2>? Type912 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetCreatedRequest2? Type913 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DatasetEvent, global::Phoenix.DatasetUpdatedRequest2>? Type914 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetUpdatedRequest2? Type915 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DatasetEvent, global::Phoenix.DatasetDeletedRequest2>? Type916 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetDeletedRequest2? Type917 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DatasetVersionEvent, global::Phoenix.DatasetVersionCreatedRequest2>? Type918 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetVersionCreatedRequest2? Type919 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.ExperimentEvent, global::Phoenix.ExperimentCreatedRequest2>? Type920 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentCreatedRequest2? Type921 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.ExperimentEvent, global::Phoenix.ExperimentUpdatedRequest2>? Type922 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentUpdatedRequest2? Type923 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.ExperimentEvent, global::Phoenix.ExperimentDeletedRequest2>? Type924 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentDeletedRequest2? Type925 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.PromptEvent, global::Phoenix.PromptCreatedRequest2>? Type926 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptCreatedRequest2? Type927 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.PromptEvent, global::Phoenix.PromptUpdatedRequest2>? Type928 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptUpdatedRequest2? Type929 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.PromptEvent, global::Phoenix.PromptDeletedRequest2>? Type930 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptDeletedRequest2? Type931 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.PromptVersionEvent, global::Phoenix.PromptVersionCreatedRequest2>? Type932 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionCreatedRequest2? Type933 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.PromptVersionTagEvent, global::Phoenix.PromptVersionTagCreatedRequest2>? Type934 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTagCreatedRequest2? Type935 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.PromptVersionTagEvent, global::Phoenix.PromptVersionTagUpdatedRequest2>? Type936 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTagUpdatedRequest2? Type937 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.PromptVersionTagEvent, global::Phoenix.PromptVersionTagDeletedRequest2>? Type938 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTagDeletedRequest2? Type939 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DecisionEvent, global::Phoenix.DecisionCreatedRequest2>? Type940 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionCreatedRequest2? Type941 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DecisionEvent, global::Phoenix.DecisionUpdatedRequest2>? Type942 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionUpdatedRequest2? Type943 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DecisionEvent, global::Phoenix.DecisionDeletedRequest2>? Type944 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionDeletedRequest2? Type945 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DecisionVersionEvent, global::Phoenix.DecisionVersionCreatedRequest2>? Type946 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionCreatedRequest2? Type947 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DecisionVersionTagEvent, global::Phoenix.DecisionVersionTagCreatedRequest2>? Type948 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTagCreatedRequest2? Type949 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DecisionVersionTagEvent, global::Phoenix.DecisionVersionTagUpdatedRequest2>? Type950 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTagUpdatedRequest2? Type951 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DecisionVersionTagEvent, global::Phoenix.DecisionVersionTagDeletedRequest2>? Type952 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTagDeletedRequest2? Type953 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.EvaluatorEvent, global::Phoenix.EvaluatorCreatedRequest2>? Type954 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorCreatedRequest2? Type955 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.EvaluatorEvent, global::Phoenix.EvaluatorUpdatedRequest2>? Type956 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorUpdatedRequest2? Type957 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.EvaluatorEvent, global::Phoenix.EvaluatorDeletedRequest2>? Type958 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDeletedRequest2? Type959 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.ProjectEvaluatorEvent, global::Phoenix.ProjectEvaluatorCreatedRequest2>? Type960 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorCreatedRequest2? Type961 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.ProjectEvaluatorEvent, global::Phoenix.ProjectEvaluatorUpdatedRequest2>? Type962 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorUpdatedRequest2? Type963 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.ProjectEvaluatorEvent, global::Phoenix.ProjectEvaluatorDeletedRequest2>? Type964 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorDeletedRequest2? Type965 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DatasetEvaluatorEvent, global::Phoenix.DatasetEvaluatorCreatedRequest2>? Type966 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorCreatedRequest2? Type967 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DatasetEvaluatorEvent, global::Phoenix.DatasetEvaluatorUpdatedRequest2>? Type968 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorUpdatedRequest2? Type969 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.DatasetEvaluatorEvent, global::Phoenix.DatasetEvaluatorDeletedRequest2>? Type970 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorDeletedRequest2? Type971 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.AnnotationConfigEvent, global::Phoenix.AnnotationConfigCreatedRequest2>? Type972 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationConfigCreatedRequest2? Type973 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.AnnotationConfigEvent, global::Phoenix.AnnotationConfigUpdatedRequest2>? Type974 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationConfigUpdatedRequest2? Type975 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.AnnotationConfigEvent, global::Phoenix.AnnotationConfigDeletedRequest2>? Type976 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationConfigDeletedRequest2? Type977 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.UserEvent, global::Phoenix.UserCreatedRequest2>? Type978 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserCreatedRequest2? Type979 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.UserEvent, global::Phoenix.UserUpdatedRequest2>? Type980 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserUpdatedRequest2? Type981 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.UserEvent, global::Phoenix.UserDeletedRequest2>? Type982 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserDeletedRequest2? Type983 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.UserApiKeyEvent, global::Phoenix.UserApiKeyCreatedRequest2>? Type984 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserApiKeyCreatedRequest2? Type985 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.UserApiKeyEvent, global::Phoenix.UserApiKeyDeletedRequest2>? Type986 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserApiKeyDeletedRequest2? Type987 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.SystemApiKeyEvent, global::Phoenix.SystemApiKeyCreatedRequest2>? Type988 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SystemApiKeyCreatedRequest2? Type989 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.SystemApiKeyEvent, global::Phoenix.SystemApiKeyDeletedRequest2>? Type990 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SystemApiKeyDeletedRequest2? Type991 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.CustomModelProviderEvent, global::Phoenix.CustomModelProviderCreatedRequest2>? Type992 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderCreatedRequest2? Type993 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.CustomModelProviderEvent, global::Phoenix.CustomModelProviderUpdatedRequest2>? Type994 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderUpdatedRequest2? Type995 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.CustomModelProviderEvent, global::Phoenix.CustomModelProviderDeletedRequest2>? Type996 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderDeletedRequest2? Type997 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.SandboxConfigEvent, global::Phoenix.SandboxConfigCreatedRequest2>? Type998 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfigCreatedRequest2? Type999 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.SandboxConfigEvent, global::Phoenix.SandboxConfigUpdatedRequest2>? Type1000 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfigUpdatedRequest2? Type1001 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.SandboxConfigEvent, global::Phoenix.SandboxConfigDeletedRequest2>? Type1002 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfigDeletedRequest2? Type1003 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AllOf<global::Phoenix.WebhookTestEvent, global::Phoenix.WebhookTestRequest2>? Type1004 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.WebhookTestRequest2? Type1005 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SessionAnnotationData>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.InsertedSessionAnnotation>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SpanDocumentAnnotationData>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.InsertedSpanDocumentAnnotation>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SpanAnnotationData>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.InsertedSpanAnnotation>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.TraceAnnotationData>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.InsertedTraceAnnotation>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem3>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.CategoricalAnnotationValue>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ChatCompletionChoice>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.List<global::Phoenix.ChatCompletionTextPart>>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ChatCompletionTextPart>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ChatContext>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ToolApproval>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ChatRequestCredential>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem5>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.CodeEvaluatorVersion>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ChatCompletionRequestMessage>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.List<string>>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem4>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsVariant1Item3>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DecisionVersionTagData>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.CategoricalAnnotationConfigData>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PromptVersionTagData>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.Span>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsVariant1Item>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DatasetEvaluator>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DecisionChoiceOption>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem6>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DecisionLabel>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DecisionScaleLevel>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.QuestionsItem>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.QuestionsItem2>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DataItem2>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.UserApiKey>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DataItem3>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ApiKey>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.CustomModelProvider>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DatasetLabel>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DecisionVersionTag>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DecisionVersion>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.Decision>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.IncompleteExperimentEvaluation>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.IncompleteExperimentRun>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.BuiltInModelProvider>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DataItem4>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.Project>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PromptVersionTag>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PromptVersion>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.Prompt>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SessionData>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.TraceData>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DataItem>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ValidationError>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<int>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.LegacyAssistantMetadataUIMessage>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PhoenixUIMessage>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.AgentSessionSummary>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DatasetExample>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DatasetSplit>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DatasetVersion>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.Dataset>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ExperimentRun>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ExperimentTag>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.Experiment>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OtlpAnyValue>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OtlpKeyValue>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OtlpEvent>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OtlpSpan>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem2>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsVariant1Item2>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PlaygroundInstanceUIContext>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PlaygroundEvaluatorUIContext>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ProjectEvaluator>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PromptMessage>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.List<global::Phoenix.ContentVariant2Item>>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ContentVariant2Item>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ToolsItem>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SandboxConfig>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SessionAnnotation>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SessionTraceData>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DataItem5>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SpanEvent>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SpanAnnotation>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<bool?, int?, double?, string, object, global::System.Collections.Generic.List<object>>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.TraceAnnotation>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.TraceSpanData>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SecretKeyValue>? ListType90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.AnyOf<string, int?>>? ListType91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ProblemFieldError>? ListType92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OneOf<string, global::System.Collections.Generic.List<string>>?>? ListType93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OneOf<string, global::System.Collections.Generic.List<string>>? ListType94 { get; set; }
    }
}