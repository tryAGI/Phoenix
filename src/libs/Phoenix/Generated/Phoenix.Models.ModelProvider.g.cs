
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelProvider
    {
        /// <summary>
        ///
        /// </summary>
        Anthropic,
        /// <summary>
        ///
        /// </summary>
        Aws,
        /// <summary>
        ///
        /// </summary>
        AzureOpenai,
        /// <summary>
        ///
        /// </summary>
        Cerebras,
        /// <summary>
        ///
        /// </summary>
        Deepseek,
        /// <summary>
        ///
        /// </summary>
        Fireworks,
        /// <summary>
        ///
        /// </summary>
        Google,
        /// <summary>
        ///
        /// </summary>
        Groq,
        /// <summary>
        ///
        /// </summary>
        Meta,
        /// <summary>
        ///
        /// </summary>
        Minimax,
        /// <summary>
        ///
        /// </summary>
        Moonshot,
        /// <summary>
        ///
        /// </summary>
        Ollama,
        /// <summary>
        ///
        /// </summary>
        Openai,
        /// <summary>
        ///
        /// </summary>
        Openrouter,
        /// <summary>
        ///
        /// </summary>
        Perplexity,
        /// <summary>
        ///
        /// </summary>
        Together,
        /// <summary>
        ///
        /// </summary>
        Typesafe,
        /// <summary>
        ///
        /// </summary>
        Xai,
        /// <summary>
        ///
        /// </summary>
        Zai,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelProvider value)
        {
            return value switch
            {
                ModelProvider.Anthropic => "ANTHROPIC",
                ModelProvider.Aws => "AWS",
                ModelProvider.AzureOpenai => "AZURE_OPENAI",
                ModelProvider.Cerebras => "CEREBRAS",
                ModelProvider.Deepseek => "DEEPSEEK",
                ModelProvider.Fireworks => "FIREWORKS",
                ModelProvider.Google => "GOOGLE",
                ModelProvider.Groq => "GROQ",
                ModelProvider.Meta => "META",
                ModelProvider.Minimax => "MINIMAX",
                ModelProvider.Moonshot => "MOONSHOT",
                ModelProvider.Ollama => "OLLAMA",
                ModelProvider.Openai => "OPENAI",
                ModelProvider.Openrouter => "OPENROUTER",
                ModelProvider.Perplexity => "PERPLEXITY",
                ModelProvider.Together => "TOGETHER",
                ModelProvider.Typesafe => "TYPESAFE",
                ModelProvider.Xai => "XAI",
                ModelProvider.Zai => "ZAI",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelProvider? ToEnum(string value)
        {
            return value switch
            {
                "ANTHROPIC" => ModelProvider.Anthropic,
                "AWS" => ModelProvider.Aws,
                "AZURE_OPENAI" => ModelProvider.AzureOpenai,
                "CEREBRAS" => ModelProvider.Cerebras,
                "DEEPSEEK" => ModelProvider.Deepseek,
                "FIREWORKS" => ModelProvider.Fireworks,
                "GOOGLE" => ModelProvider.Google,
                "GROQ" => ModelProvider.Groq,
                "META" => ModelProvider.Meta,
                "MINIMAX" => ModelProvider.Minimax,
                "MOONSHOT" => ModelProvider.Moonshot,
                "OLLAMA" => ModelProvider.Ollama,
                "OPENAI" => ModelProvider.Openai,
                "OPENROUTER" => ModelProvider.Openrouter,
                "PERPLEXITY" => ModelProvider.Perplexity,
                "TOGETHER" => ModelProvider.Together,
                "TYPESAFE" => ModelProvider.Typesafe,
                "XAI" => ModelProvider.Xai,
                "ZAI" => ModelProvider.Zai,
                _ => null,
            };
        }
    }
}