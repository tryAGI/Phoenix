
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.BuiltInEvaluatorDefinition))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem3>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsItem3), TypeInfoPropertyName = "OutputConfigsItem32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CategoricalAnnotationConfigData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ContinuousAnnotationConfigData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.FreeformAnnotationConfigData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType), TypeInfoPropertyName = "BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OptimizationDirection), TypeInfoPropertyName = "OptimizationDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.CategoricalAnnotationValue>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CategoricalAnnotationValue))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ChoiceScoring))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CodeEvaluatorDefinition))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.LanguageName), TypeInfoPropertyName = "LanguageName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.InputMapping))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsItem), TypeInfoPropertyName = "OutputConfigsItem2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminatorType), TypeInfoPropertyName = "CodeEvaluatorDefinitionOutputConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CodeEvaluatorVersion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CodeEvaluatorVersionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem5>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsItem5), TypeInfoPropertyName = "OutputConfigsItem52")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminatorType), TypeInfoPropertyName = "CodeEvaluatorVersionRequestOutputConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CodeEvaluatorVersionsResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.CodeEvaluatorVersion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateAnnotationConfigData), TypeInfoPropertyName = "CreateAnnotationConfigData2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateCodeEvaluatorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem4>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsItem4), TypeInfoPropertyName = "OutputConfigsItem42")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminatorType), TypeInfoPropertyName = "CreateCodeEvaluatorRequestOutputConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateDatasetEvaluatorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item3>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsVariant1Item3), TypeInfoPropertyName = "OutputConfigsVariant1Item32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType), TypeInfoPropertyName = "CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateDecisionEvaluatorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionEvaluatorDecisionInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionScoringConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateLLMEvaluatorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.LLMEvaluatorPromptInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.CategoricalAnnotationConfigData>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateProjectEvaluatorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.EvaluationTarget), TypeInfoPropertyName = "EvaluationTarget2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreatedCodeEvaluatorVersion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreatedCodeEvaluatorVersionResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DatasetEvaluator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DatasetEvaluatorEvaluatorType), TypeInfoPropertyName = "DatasetEvaluatorEvaluatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsVariant1Item), TypeInfoPropertyName = "OutputConfigsVariant1Item2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType), TypeInfoPropertyName = "DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DatasetEvaluatorResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DatasetEvaluatorsResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.DatasetEvaluator>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionEvaluatorDecision))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.Selector2), TypeInfoPropertyName = "Selector22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionSelector))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.LatestDecisionVersionSelector))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType), TypeInfoPropertyName = "DecisionEvaluatorDecisionSelectorDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionEvaluatorDefinition))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem6>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsItem6), TypeInfoPropertyName = "OutputConfigsItem62")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminatorType), TypeInfoPropertyName = "DecisionEvaluatorDefinitionOutputConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.Questions), TypeInfoPropertyName = "Questions2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PredicateScoring))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ScaleScoring))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionScoringConfigQuestionsDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType), TypeInfoPropertyName = "DecisionScoringConfigQuestionsDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.EvaluatorDefinitionResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.Data3), TypeInfoPropertyName = "Data32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.LLMEvaluatorDefinition))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType), TypeInfoPropertyName = "EvaluatorDefinitionResponseBodyDataDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.EvaluatorDefinitionsResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.DataItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DataItem2), TypeInfoPropertyName = "DataItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType), TypeInfoPropertyName = "EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.Evaluator), TypeInfoPropertyName = "Evaluator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.LLMEvaluatorPrompt))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.Selector), TypeInfoPropertyName = "Selector2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PromptVersionSelector))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.LatestPromptVersionSelector))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.LLMEvaluatorPromptSelectorDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType), TypeInfoPropertyName = "LLMEvaluatorPromptSelectorDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchCodeEvaluatorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsItem2), TypeInfoPropertyName = "OutputConfigsItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminatorType), TypeInfoPropertyName = "PatchCodeEvaluatorRequestOutputConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchDatasetEvaluatorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsVariant1Item2), TypeInfoPropertyName = "OutputConfigsVariant1Item22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType), TypeInfoPropertyName = "PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchDecisionEvaluatorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchLLMEvaluatorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchProjectEvaluatorRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ProjectEvaluator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ProjectEvaluatorEvaluatorType), TypeInfoPropertyName = "ProjectEvaluatorEvaluatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ProjectEvaluatorResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ProjectEvaluatorsResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.ProjectEvaluator>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.BindingCounts))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ProblemDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.ProblemFieldError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ProblemFieldError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateEvaluatorRequest), TypeInfoPropertyName = "CreateEvaluatorRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateEvaluatorRequestDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateEvaluatorRequestDiscriminatorType), TypeInfoPropertyName = "CreateEvaluatorRequestDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchEvaluatorRequest), TypeInfoPropertyName = "PatchEvaluatorRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchEvaluatorRequestDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchEvaluatorRequestDiscriminatorType), TypeInfoPropertyName = "PatchEvaluatorRequestDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.GetEvaluatorsType), TypeInfoPropertyName = "GetEvaluatorsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsItem3?), TypeInfoPropertyName = "NullableOutputConfigsItem32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType?), TypeInfoPropertyName = "NullableBuiltInEvaluatorDefinitionOutputConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OptimizationDirection?), TypeInfoPropertyName = "NullableOptimizationDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.LanguageName?), TypeInfoPropertyName = "NullableLanguageName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsItem?), TypeInfoPropertyName = "NullableOutputConfigsItem2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminatorType?), TypeInfoPropertyName = "NullableCodeEvaluatorDefinitionOutputConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsItem5?), TypeInfoPropertyName = "NullableOutputConfigsItem52")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminatorType?), TypeInfoPropertyName = "NullableCodeEvaluatorVersionRequestOutputConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateAnnotationConfigData?), TypeInfoPropertyName = "NullableCreateAnnotationConfigData2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsItem4?), TypeInfoPropertyName = "NullableOutputConfigsItem42")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminatorType?), TypeInfoPropertyName = "NullableCreateCodeEvaluatorRequestOutputConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsVariant1Item3?), TypeInfoPropertyName = "NullableOutputConfigsVariant1Item32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType?), TypeInfoPropertyName = "NullableCreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.EvaluationTarget?), TypeInfoPropertyName = "NullableEvaluationTarget2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DatasetEvaluatorEvaluatorType?), TypeInfoPropertyName = "NullableDatasetEvaluatorEvaluatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsVariant1Item?), TypeInfoPropertyName = "NullableOutputConfigsVariant1Item2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType?), TypeInfoPropertyName = "NullableDatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.Selector2?), TypeInfoPropertyName = "NullableSelector22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType?), TypeInfoPropertyName = "NullableDecisionEvaluatorDecisionSelectorDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsItem6?), TypeInfoPropertyName = "NullableOutputConfigsItem62")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminatorType?), TypeInfoPropertyName = "NullableDecisionEvaluatorDefinitionOutputConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.Questions?), TypeInfoPropertyName = "NullableQuestions2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType?), TypeInfoPropertyName = "NullableDecisionScoringConfigQuestionsDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.Data3?), TypeInfoPropertyName = "NullableData32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType?), TypeInfoPropertyName = "NullableEvaluatorDefinitionResponseBodyDataDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DataItem2?), TypeInfoPropertyName = "NullableDataItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType?), TypeInfoPropertyName = "NullableEvaluatorDefinitionsResponseBodyDataItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.Evaluator?), TypeInfoPropertyName = "NullableEvaluator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.Selector?), TypeInfoPropertyName = "NullableSelector2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType?), TypeInfoPropertyName = "NullableLLMEvaluatorPromptSelectorDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsItem2?), TypeInfoPropertyName = "NullableOutputConfigsItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminatorType?), TypeInfoPropertyName = "NullablePatchCodeEvaluatorRequestOutputConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.OutputConfigsVariant1Item2?), TypeInfoPropertyName = "NullableOutputConfigsVariant1Item22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType?), TypeInfoPropertyName = "NullablePatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ProjectEvaluatorEvaluatorType?), TypeInfoPropertyName = "NullableProjectEvaluatorEvaluatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateEvaluatorRequest?), TypeInfoPropertyName = "NullableCreateEvaluatorRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateEvaluatorRequestDiscriminatorType?), TypeInfoPropertyName = "NullableCreateEvaluatorRequestDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchEvaluatorRequest?), TypeInfoPropertyName = "NullablePatchEvaluatorRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchEvaluatorRequestDiscriminatorType?), TypeInfoPropertyName = "NullablePatchEvaluatorRequestDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.GetEvaluatorsType?), TypeInfoPropertyName = "NullableGetEvaluatorsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem3>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.CategoricalAnnotationValue>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem5>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.CodeEvaluatorVersion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem4>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.OutputConfigsVariant1Item3>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.CategoricalAnnotationConfigData>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.OutputConfigsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.DatasetEvaluator>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem6>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.DataItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.OutputConfigsVariant1Item2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.ProjectEvaluator>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.ProblemFieldError>))]
    internal sealed partial class EvaluatorsSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EvaluatorsSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static EvaluatorsSourceGenerationContext Default { get; } = new(DefaultOptions);

        private EvaluatorsSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::Phoenix.JsonConverters.OutputConfigsItem3JsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.OutputConfigsItemJsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.OutputConfigsItem5JsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.CreateAnnotationConfigDataJsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.OutputConfigsItem4JsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.OutputConfigsVariant1Item3JsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.OutputConfigsVariant1ItemJsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.Selector2JsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.OutputConfigsItem6JsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.QuestionsJsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.Data3JsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.DataItem2JsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.EvaluatorJsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.SelectorJsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.OutputConfigsItem2JsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.OutputConfigsVariant1Item2JsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.CreateEvaluatorRequestJsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.PatchEvaluatorRequestJsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<long?, string>());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<long?, string>());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<long?, string>());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<bool?, int?, double?, string, object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<string, int?>());
            options.Converters.Add(new global::Phoenix.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Phoenix.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.DatasetEvaluatorEvaluatorType)

                    || typeToConvert == typeof(global::Phoenix.DatasetEvaluatorEvaluatorType?)

                    || typeToConvert == typeof(global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.EvaluationTarget)

                    || typeToConvert == typeof(global::Phoenix.EvaluationTarget?)

                    || typeToConvert == typeof(global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.LanguageName)

                    || typeToConvert == typeof(global::Phoenix.LanguageName?)

                    || typeToConvert == typeof(global::Phoenix.OptimizationDirection)

                    || typeToConvert == typeof(global::Phoenix.OptimizationDirection?)

                    || typeToConvert == typeof(global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.ProjectEvaluatorEvaluatorType)

                    || typeToConvert == typeof(global::Phoenix.ProjectEvaluatorEvaluatorType?)

                    || typeToConvert == typeof(global::Phoenix.CreateEvaluatorRequestDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.CreateEvaluatorRequestDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.PatchEvaluatorRequestDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.PatchEvaluatorRequestDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.GetEvaluatorsType)

                    || typeToConvert == typeof(global::Phoenix.GetEvaluatorsType?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.BuiltInEvaluatorDefinitionOutputConfigDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.BuiltInEvaluatorDefinitionOutputConfigDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.CodeEvaluatorDefinitionOutputConfigDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.CodeEvaluatorDefinitionOutputConfigDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.CodeEvaluatorVersionRequestOutputConfigDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.CodeEvaluatorVersionRequestOutputConfigDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.CreateCodeEvaluatorRequestOutputConfigDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.CreateCodeEvaluatorRequestOutputConfigDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DatasetEvaluatorEvaluatorType))
                {
                    return new global::Phoenix.JsonConverters.DatasetEvaluatorEvaluatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DatasetEvaluatorEvaluatorType?))
                {
                    return new global::Phoenix.JsonConverters.DatasetEvaluatorEvaluatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.DecisionEvaluatorDecisionSelectorDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.DecisionEvaluatorDecisionSelectorDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.DecisionEvaluatorDefinitionOutputConfigDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.DecisionEvaluatorDefinitionOutputConfigDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.DecisionScoringConfigQuestionsDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.DecisionScoringConfigQuestionsDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.EvaluationTarget))
                {
                    return new global::Phoenix.JsonConverters.EvaluationTargetJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.EvaluationTarget?))
                {
                    return new global::Phoenix.JsonConverters.EvaluationTargetNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.EvaluatorDefinitionResponseBodyDataDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.EvaluatorDefinitionResponseBodyDataDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.LLMEvaluatorPromptSelectorDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.LLMEvaluatorPromptSelectorDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.LanguageName))
                {
                    return new global::Phoenix.JsonConverters.LanguageNameJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.LanguageName?))
                {
                    return new global::Phoenix.JsonConverters.LanguageNameNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.OptimizationDirection))
                {
                    return new global::Phoenix.JsonConverters.OptimizationDirectionJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.OptimizationDirection?))
                {
                    return new global::Phoenix.JsonConverters.OptimizationDirectionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.PatchCodeEvaluatorRequestOutputConfigDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.PatchCodeEvaluatorRequestOutputConfigDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.ProjectEvaluatorEvaluatorType))
                {
                    return new global::Phoenix.JsonConverters.ProjectEvaluatorEvaluatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.ProjectEvaluatorEvaluatorType?))
                {
                    return new global::Phoenix.JsonConverters.ProjectEvaluatorEvaluatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.CreateEvaluatorRequestDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.CreateEvaluatorRequestDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.CreateEvaluatorRequestDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.CreateEvaluatorRequestDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.PatchEvaluatorRequestDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.PatchEvaluatorRequestDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.PatchEvaluatorRequestDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.PatchEvaluatorRequestDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.GetEvaluatorsType))
                {
                    return new global::Phoenix.JsonConverters.GetEvaluatorsTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.GetEvaluatorsType?))
                {
                    return new global::Phoenix.JsonConverters.GetEvaluatorsTypeNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new EvaluatorsSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}