using Microsoft.Windows.ApplicationModel.Resources;
using System;
using System.Collections.Generic;
using System.Text;

namespace PersFinanceManager.Resources
{
    internal static class ResourceManager
    {
        //   ---   Private Constants   ---

        /// <summary>
        /// Constant string containing the prefix for generic strings.
        /// </summary>
        private const string GENERIC_STRING_PREFIX = "Generic";

        /// <summary>
        /// Constant string containing the prefix for word strings.
        /// </summary>
        private const string WORD_STRING_PREFIX = "Words";

        /// <summary>
        /// Constant string containing the suffix for singular word strings.
        /// </summary>
        private const string WORD_STRING_SINGULAR_SUFFIX = "Singular";

        /// <summary>
        /// Constant string containing the suffix for singular word strings.
        /// </summary>
        private const string WORD_STRING_PLURAL_SUFFIX = "Plural";

        //   ---   Public Properties   ---

        /// <summary>
        /// Gets the <see cref="ResourceLoader"/> instance that can be used to load resources such as UI strings.
        /// </summary>
        public static ResourceLoader DefaultResourceLoader { get; } = new ResourceLoader();

        //   ---   Public Methods   ---

        /// <summary>
        /// Method used to get a language specific generic string.
        /// </summary>
        /// <param name="name">Name of the string without the <c>Generic/</c> prefix.</param>
        /// <returns>The language specific generic string.</returns>
        public static string GetGenericString(string name)
            => GetString($"{GENERIC_STRING_PREFIX}/{name}");

        /// <summary>
        /// Method used to get a language specific string.
        /// </summary>
        /// <param name="name">Name of the string.</param>
        /// <returns>The language specific string.</returns>
        public static string GetString(string name)
            => DefaultResourceLoader.GetString(name);

        /// <summary>
        /// Method used to get a singular or plural word.
        /// </summary>
        /// <param name="name">Name of the word.</param>
        /// <param name="singular">
        /// <see langword="true"/>: the singular form of the word is returned,
        /// <see langword="false"/>: the plural form of the word is returned.
        /// </param>
        /// <returns>The singular or plural string.</returns>
        public static string GetWordString(string name, bool singular)
            => DefaultResourceLoader.GetString($"{WORD_STRING_PREFIX}/{name}/{(singular ? WORD_STRING_SINGULAR_SUFFIX : WORD_STRING_PLURAL_SUFFIX)}");

        /// <summary>
        /// Method used to get a singular or plural word based on a number.
        /// </summary>
        /// <param name="name">Name of the word.</param>
        /// <param name="number">The value defining whether the singular or the plural word is returned.</param>
        /// <returns>The singular or plural string.</returns>
        public static string GetWordString(string name, double number)
            => GetWordString(name, number <= 1.0);
    }
}
