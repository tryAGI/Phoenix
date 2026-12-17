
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
        public global::Phoenix.AnnotationResult? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnonymousUser? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ApiKey? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ApiKeyData? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ApiKeyUser? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AppContext? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssignAnnotationConfigToProjectResponseBody? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data8? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CategoricalAnnotationConfig? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ContinuousAnnotationConfig? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.FreeformAnnotationConfig? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssignAnnotationConfigToProjectResponseBodyDataDiscriminator? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssignAnnotationConfigToProjectResponseBodyDataDiscriminatorType? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssistantMessageMetadataUsage? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssistantMessageMetadataUsageTokens? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssistantMessageMetadataUsageCacheTokenDetails? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInEvaluatorDefinition? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem3>? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem3? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CategoricalAnnotationConfigData? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ContinuousAnnotationConfigData? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.FreeformAnnotationConfigData? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminator? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInModelProvider? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ModelProvider? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OptimizationDirection? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.CategoricalAnnotationValue>? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CategoricalAnnotationValue? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletion? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatCompletionChoice>? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionChoice? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionUsage? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionMessage? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionErrorDetail? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionErrorResponse? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionRequestMessage? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionRequestMessageRole? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.IList<global::Phoenix.ChatCompletionTextPart>>? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatCompletionTextPart>? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionTextPart? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionStreamOptions? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionUsagePromptTokensDetails? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatContext? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectUIContext? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceUIContext? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionUIContext? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptUIContext? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionUIContext? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanUIContext? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundUIContext? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorUIContext? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LlmEvaluatorUIContext? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetUIContext? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GraphQLContext? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.WebAccessContext? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubagentsContext? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatContextDiscriminator? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatContextDiscriminatorType? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatRequestBody? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatContext>? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatRequestBodyEditPermission? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixUIMessage? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesToolOutputAvailablePart? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesToolOutputErrorPart? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesDynamicToolOutputAvailablePart? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesDynamicToolOutputErrorPart? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ToolApproval>? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApproval? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatRequestCredential>? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatRequestCredential? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChoiceScoring? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CloneDecisionRequestBody? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CloneDecisionResponseBody? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Decision? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ClonePromptRequestBody? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ClonePromptResponseBody? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Prompt? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorDefinition? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LanguageName? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InputMapping? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem>? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminator? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminatorType? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersion? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersionRequest? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem5>? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem5? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminator? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminatorType? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersionsResponseBody? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.CodeEvaluatorVersion>? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CompactAgentSessionRequestBody? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CompactAgentSessionResponseBody? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAgentSessionRequestBody? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAgentSessionResponseBody? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatedAgentSession? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigData? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigDataDiscriminator? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigDataDiscriminatorType? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigResponseBody? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data5? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigResponseBodyDataDiscriminator? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigResponseBodyDataDiscriminatorType? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateApiKeyRequestBody? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateApiKeyResponseBody? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatedApiKey? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateChatCompletionRequestBody? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatCompletionRequestMessage>? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.IList<string>>? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateCodeEvaluatorRequest? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem4>? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem4? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminator? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminatorType? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetEvaluatorRequest? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item3>? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsVariant1Item3? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetLabelRequestBody? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetLabelResponseBody? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetSplitRequestBody? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetSplitResponseBody? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetSplit? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionEvaluatorRequest? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecisionInput? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScoringConfig? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionRequestBody? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionData? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionData? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionVersionTagData>? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTagData? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionResponseBody? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersion? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionVersionRequestBody? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionVersionResponseBody? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionVersionTagResponseBody? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTag? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentRequestBody? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentResponseBody? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Experiment? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentRunRequestBody? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentRunResponseBody? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentRunResponseBodyData? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateLLMEvaluatorRequest? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPromptInput? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.CategoricalAnnotationConfigData>? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateProjectEvaluatorRequest? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluationTarget? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateProjectRequestBody? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateProjectResponseBody? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Project? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptRequestBody? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptData? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionData? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PromptVersionTagData>? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTagData? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptResponseBody? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersion? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptVersionRequestBody? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptVersionResponseBody? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptVersionTagResponseBody? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTag? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSessionNoteRequestBody? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionNoteData? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSessionNoteResponseBody? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSpanNoteRequestBody? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanNoteData? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSpanNoteResponseBody? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSpansRequestBody? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Span>? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Span? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSpansResponseBody? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateTraceNoteRequestBody? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceNoteData? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateTraceNoteResponseBody? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserRequestBody? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.User? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUserData? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2UserData? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUserData? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserRequestBodyUserDiscriminator? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserRequestBodyUserDiscriminatorAuthMethod? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserResponseBody? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data2? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUser? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2User? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUser? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserResponseBodyDataDiscriminator? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserResponseBodyDataDiscriminatorAuthMethod? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatedCodeEvaluatorVersion? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatedCodeEvaluatorVersionResponseBody? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProvider? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderSdk? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataUIPart? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Dataset? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluator? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorEvaluatorType? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item>? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsVariant1Item? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminator? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorResponseBody? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorsResponseBody? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetEvaluator>? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetExample? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetExampleSource? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetVersion? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetWithExampleCount? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionChoiceOption? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionChoiceQuestion? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionChoiceOption>? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecision? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Selector2? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionSelector? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LatestDecisionVersionSelector? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminator? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDefinition? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem6>? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem6? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminator? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminatorType? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionJsonState? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionLabel? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionLabelData? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionLabelResponseBody? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionLabelsResponseBody? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionLabel>? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionPredicateCriteria? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionPredicateQuestion? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScaleLevel? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScaleQuestion? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionScaleLevel>? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Questions? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PredicateScoring? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ScaleScoring? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScoringConfigQuestionsDiscriminator? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionTextState? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTemplateFormat? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.State? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionStateDiscriminator? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionStateDiscriminatorType? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.QuestionsItem>? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.QuestionsItem? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionQuestionDiscriminator? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionQuestionDiscriminatorType? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.State2? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataStateDiscriminator? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataStateDiscriminatorType? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.QuestionsItem2>? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.QuestionsItem2? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataQuestionDiscriminator? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataQuestionDiscriminatorType? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteAnnotationConfigResponseBody? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data6? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteAnnotationConfigResponseBodyDataDiscriminator? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteAnnotationConfigResponseBodyDataDiscriminatorType? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteSessionsRequestBody? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DynamicToolApprovalRequestedPart? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<global::Phoenix.ToolApprovalRequested, global::Phoenix.ToolApprovalResponded>? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApprovalRequested? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApprovalResponded? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DynamicToolApprovalRespondedPart? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DynamicToolInputAvailablePart? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DynamicToolOutputDeniedPart? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionResponseBody? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data3? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorDefinition? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminator? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionsResponseBody? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem2>? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem2? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminator? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentEvaluationResult? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentRun? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentTag? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.FileUIPart? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAgentSessionResponseBody? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAllUserApiKeysResponseBody? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.UserApiKey>? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserApiKey? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigResponseBody? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data4? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigResponseBodyDataDiscriminator? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigResponseBodyDataDiscriminatorType? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigsResponseBody? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem3>? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem3? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigsResponseBodyDataItemDiscriminator? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigsResponseBodyDataItemDiscriminatorType? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetApiKeysResponseBody? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ApiKey>? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetCustomModelProvidersResponseBody? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.CustomModelProvider>? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDatasetLabelResponseBody? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDatasetLabelsResponseBody? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetLabel>? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDatasetResponseBody? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionLabelsResponseBody? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionResponseBody? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionVersionResponseBody? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionVersionTagsResponseBody? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionVersionTag>? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionVersionsResponseBody? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionVersion>? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionsResponseBody? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Decision>? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetExperimentResponseBody? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetIncompleteEvaluationsResponseBody? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.IncompleteExperimentEvaluation>? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.IncompleteExperimentEvaluation? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetIncompleteExperimentRunsResponseBody? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.IncompleteExperimentRun>? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.IncompleteExperimentRun? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetModelProvidersResponseBody? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.BuiltInModelProvider>? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectAnnotationConfigsResponseBody? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem4>? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem4? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectAnnotationConfigsResponseBodyDataItemDiscriminator? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectAnnotationConfigsResponseBodyDataItemDiscriminatorType? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectResponseBody? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectsResponseBody? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Project>? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetPromptResponseBody? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetPromptVersionTagsResponseBody? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PromptVersionTag>? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetPromptVersionsResponseBody? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PromptVersion>? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetPromptsResponseBody? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Prompt>? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSessionResponseBody? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionData? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSessionsResponseBody? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SessionData>? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSpanResponseBody? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetTracesResponseBody? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.TraceData>? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceData? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetUsersResponseBody? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem>? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetUsersResponseBodyDataItemDiscriminator? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetUsersResponseBodyDataItemDiscriminatorAuthMethod? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetViewerResponseBody? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetViewerResponseBodyDataDiscriminator? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetViewerResponseBodyDataDiscriminatorAuthMethod? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.HTTPValidationError? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ValidationError>? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ValidationError? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<int>? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUserRole? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUserDataRole? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPrompt? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Selector? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionSelector? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LatestPromptVersionSelector? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPromptSelectorDiscriminator? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyAssistantMessageMetadata? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TurnTraceContext? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyAssistantMetadataUIMessage? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyAssistantMetadataUIMessageRole? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TextUIPart? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ReasoningUIPart? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesToolInputStreamingPart? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolInputAvailablePart? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesToolOutputAvailablePart? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesToolOutputErrorPart? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApprovalRequestedPart? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApprovalRespondedPart? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolOutputDeniedPart? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesDynamicToolInputStreamingPart? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesDynamicToolOutputAvailablePart? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesDynamicToolOutputErrorPart? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SourceUrlUIPart? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SourceDocumentUIPart? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.StepStartUIPart? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRegenerateMessage? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.LegacyAssistantMetadataUIMessage>? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRegenerateMessageEditPermission? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRequest? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatSubmitMessage? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRequestDiscriminator? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRequestDiscriminatorTrigger? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatSubmitMessageEditPermission? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListAgentSessionMessagesResponseBody? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PhoenixUIMessage>? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListAgentSessionsResponseBody? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.AgentSessionSummary>? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetExamplesData? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetExample>? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetExamplesResponseBody? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetLabelsForDatasetResponseBody? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetSplitsResponseBody? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetSplit>? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetVersionsResponseBody? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetVersion>? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetsResponseBody? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Dataset>? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListExperimentRunsResponseBody? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ExperimentRun>? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListExperimentTagsResponseBody? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ExperimentTag>? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListExperimentsResponseBody? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Experiment>? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUserRole? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUserDataRole? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.MessageMetadata? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixVariant1? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixAssistantMessageMetadata? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixUserMessageMetadata? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.MessageMetadataPhoenixVariant1Discriminator? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.MessageMetadataPhoenixVariant1DiscriminatorType? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAIMessageMetadata? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2UserRole? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2UserDataRole? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpAnyValue? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpArrayValue? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<double?, global::Phoenix.OtlpDoubleValue?, string>? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpDoubleValue? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<int?, string>? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OtlpAnyValue>? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpEvent? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OtlpKeyValue>? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpKeyValue? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<long?, string>? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpKind? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpSpan? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OtlpEvent>? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<global::Phoenix.OtlpKind?, int?>? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpStatus? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpSpansResponseBody? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OtlpSpan>? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchAgentSessionRequestBody? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchAgentSessionResponseBody? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchCodeEvaluatorRequest? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem2>? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem2? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminator? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminatorType? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDatasetEvaluatorRequest? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item2>? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsVariant1Item2? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionEvaluatorRequest? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionLabelRequestBody? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionRequestBody? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionResponseBody? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchLLMEvaluatorRequest? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchProjectEvaluatorRequest? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchPromptRequestBody? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchPromptResponseBody? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixUIMessageRole? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesToolInputStreamingPart? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesDynamicToolInputStreamingPart? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UIContexts? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixUserMessageMetadataEditPermission? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundBuiltinModelUIContext? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundCustomProviderModelUIContext? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorTaskUIContext? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorTaskUIContextEvaluatorKind? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorUIContext? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorUIContextKind? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundExperimentScaffoldUIContext? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContext? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ModelVariant1? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextModelVariant1Discriminator? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextModelVariant1DiscriminatorType? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TaskVariant1? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundPromptTaskUIContext? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextTaskVariant1Discriminator? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundUIContextTaskKind? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PlaygroundInstanceUIContext>? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PlaygroundEvaluatorUIContext>? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluator? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorEvaluatorType? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorResponseBody? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorsResponseBody? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ProjectEvaluator>? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectRetentionPolicyData? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicInvocationParameters? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicInvocationParametersContent? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicOutputConfig? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Thinking? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigDisabled? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigEnabled? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigAdaptive? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicInvocationParametersContentThinkingDiscriminator? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicInvocationParametersContentThinkingDiscriminatorType? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicOutputConfigEffort? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigAdaptiveDisplay? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigEnabledDisplay? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAwsInvocationParameters? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAwsInvocationParametersContent? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAzureOpenAIInvocationParameters? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAzureOpenAIInvocationParametersContent? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAzureOpenAIInvocationParametersContentReasoningEffort? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptCerebrasInvocationParameters? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptCerebrasInvocationParametersContent? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptCerebrasInvocationParametersContentReasoningEffort? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptChatTemplate? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PromptMessage>? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMessage? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptDeepSeekInvocationParameters? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptDeepSeekInvocationParametersContent? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptDeepSeekInvocationParametersContentReasoningEffort? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptFireworksInvocationParameters? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptFireworksInvocationParametersContent? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptFireworksInvocationParametersContentReasoningEffort? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGoogleInvocationParameters? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGoogleInvocationParametersContent? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGoogleThinkingConfig? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGoogleThinkingConfigThinkingLevel? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGroqInvocationParameters? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGroqInvocationParametersContent? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGroqInvocationParametersContentReasoningEffort? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMessageRole? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.IList<global::Phoenix.ContentVariant2Item>>? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ContentVariant2Item>? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ContentVariant2Item? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TextContentPart? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolCallContentPart? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolResultContentPart? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMessageContentVariant2ItemDiscriminator? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMessageContentVariant2ItemDiscriminatorType? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMetaInvocationParameters? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMetaInvocationParametersContent? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMetaInvocationParametersContentReasoningEffort? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMoonshotInvocationParameters? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMoonshotInvocationParametersContent? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMoonshotInvocationParametersContentReasoningEffort? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOllamaInvocationParameters? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOllamaInvocationParametersContent? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOllamaInvocationParametersContentReasoningEffort? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOpenAIInvocationParameters? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOpenAIInvocationParametersContent? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOpenAIInvocationParametersContentReasoningEffort? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptPerplexityInvocationParameters? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptPerplexityInvocationParametersContent? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptPerplexityInvocationParametersContentReasoningEffort? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptResponseFormatJSONSchema? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptResponseFormatJSONSchemaDefinition? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptStringTemplate? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTemplateType? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTogetherInvocationParameters? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTogetherInvocationParametersContent? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTogetherInvocationParametersContentReasoningEffort? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolChoiceNone? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolChoiceOneOrMore? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolChoiceSpecificFunctionTool? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolChoiceZeroOrMore? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolFunction? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolFunctionDefinition? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolRaw? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTools? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ToolsItem>? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolsItem? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolsToolDiscriminator? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolsToolDiscriminatorType? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolChoice? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolsToolChoiceDiscriminator? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolsToolChoiceDiscriminatorType? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Template? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTemplateDiscriminator? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTemplateDiscriminatorType? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InvocationParameters? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptXAIInvocationParameters? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptZAIInvocationParameters? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionInvocationParametersDiscriminator? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionInvocationParametersDiscriminatorType? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ResponseFormatVariant1? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionResponseFormatVariant1Discriminator? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionResponseFormatVariant1DiscriminatorType? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Template2? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataTemplateDiscriminator? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataTemplateDiscriminatorType? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InvocationParameters2? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataInvocationParametersDiscriminator? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataInvocationParametersDiscriminatorType? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ResponseFormatVariant12? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataResponseFormatVariant1Discriminator? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataResponseFormatVariant1DiscriminatorType? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptXAIInvocationParametersContent? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptXAIInvocationParametersContentReasoningEffort? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptZAIInvocationParametersContent? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptZAIInvocationParametersContentReasoningEffort? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ReasoningUIPartState? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ResponseBodyUpsertOrDeleteSecretsResult? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertOrDeleteSecretsResult? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfig? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfigsResponseBody? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SandboxConfig>? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SecretKeyValue? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotation? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationSource? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationAnnotatorKind? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationDataAnnotatorKind? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationsResponseBody? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SessionAnnotation>? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SessionTraceData>? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionTraceData? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetDatasetLabelsForDatasetResponseBody? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetDatasetLabelsRequestBody? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetDecisionLabelsRequestBody? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetExperimentTagRequestBody? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetExperimentTagResponseBody? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectAnnotationConfigsRequestBody? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectAnnotationConfigsResponseBody? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem5>? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem5? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectAnnotationConfigsResponseBodyDataItemDiscriminator? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectAnnotationConfigsResponseBodyDataItemDiscriminatorType? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectRetentionPolicyRequestBody? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectRetentionPolicyResponseBody? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanContext? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SpanEvent>? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanEvent? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotation? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationSource? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationAnnotatorKind? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationDataAnnotatorKind? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationsResponseBody? Type677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SpanAnnotation>? Type678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanDocumentAnnotationDataAnnotatorKind? Type679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpansResponseBody? Type680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubmitAgentSessionToolApprovalsRequestBody? Type681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubmitAgentSessionToolApprovalsResponseBody? Type682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubmitAgentSessionToolOutputsRequestBody? Type683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubmitAgentSessionToolOutputsResponseBody? Type684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TextUIPartState? Type685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolCallFunction? Type686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolCallContentPartToolCallDiscriminator? Type687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolCallContentPartToolCallDiscriminatorType? Type688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<bool?, int?, double?, string, object, global::System.Collections.Generic.IList<object>>? Type689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotation? Type690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationSource? Type691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationAnnotatorKind? Type692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationDataAnnotatorKind? Type693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationsResponseBody? Type694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.TraceAnnotation>? Type695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.TraceSpanData>? Type696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceSpanData? Type697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TransferTracesData? Type698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TransferTracesRequestBody? Type699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TransferTracesResponseBody? Type700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateAnnotationConfigResponseBody? Type701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data7? Type702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateAnnotationConfigResponseBodyDataDiscriminator? Type703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateAnnotationConfigResponseBodyDataDiscriminatorType? Type704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateDatasetLabelRequestBody? Type705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateDatasetLabelResponseBody? Type706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateDatasetSplitRequestBody? Type707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateDatasetSplitResponseBody? Type708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateExperimentRequestBody? Type709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateExperimentResponseBody? Type710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateProjectRequestBody? Type711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateProjectResponseBody? Type712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetData? Type713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetResponseBody? Type714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertExperimentEvaluationRequestBody? Type715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertExperimentEvaluationRequestBodyAnnotatorKind? Type716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertExperimentEvaluationResponseBody? Type717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertExperimentEvaluationResponseBodyData? Type718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertOrDeleteSecretsRequest? Type719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SecretKeyValue>? Type720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.AnyOf<string, int?>>? Type721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, int?>? Type722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentErrorChunk? Type723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentErrorData? Type724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BindingCounts? Type725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixToolCallCallbackProviderMetadata? Type726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixToolCallCallbackProviderMetadataToolExecutionEnvironment? Type727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixToolCallProviderMetadata? Type728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixToolCallProviderMetadataToolExecutionEnvironment? Type729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProblemDetail? Type730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ProblemFieldError>? Type731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProblemFieldError? Type732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionSummaryChunk? Type733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TranscriptPersistedChunk? Type734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TranscriptPersistedData? Type735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetRequest? Type736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetRequestAction? Type737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OneOf<string, global::System.Collections.Generic.IList<string>>?>? Type738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OneOf<string, global::System.Collections.Generic.IList<string>>? Type739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetRequest2? Type740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateEvaluatorRequest? Type742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateEvaluatorRequestDiscriminator? Type743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateEvaluatorRequestDiscriminatorType? Type744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchEvaluatorRequest? Type745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchEvaluatorRequestDiscriminator? Type746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchEvaluatorRequestDiscriminatorType? Type747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteSpanAnnotationsAnnotatorKind? Type748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteTraceAnnotationsAnnotatorKind? Type749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteSessionAnnotationsAnnotatorKind? Type750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetEvaluatorsType? Type751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListProjectTracesSort? Type752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListProjectTracesOrder? Type753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanSearchSort? Type754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanSearchOrder? Type755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSpansSort? Type756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSpansOrder? Type757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetModelProvidersModelType? Type758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListProjectSessionsOrder? Type759 { get; set; }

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