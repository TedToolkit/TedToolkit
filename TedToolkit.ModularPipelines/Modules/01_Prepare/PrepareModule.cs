// -----------------------------------------------------------------------
// <copyright file="PrepareModule.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

using ModularPipelines.Attributes;
using ModularPipelines.Modules;

namespace TedToolkit.ModularPipelines.Modules;

/// <summary>
/// Prepare module.
/// </summary>
/// <typeparam name="T">return type.</typeparam>
[DependsOnAllModulesInheritingFrom(typeof(CleanModule<>))]
public abstract class PrepareModule<T> : Module<T>;