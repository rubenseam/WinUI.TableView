using Microsoft.UI.Xaml;
using System;
using System.Collections;
using System.Collections.Generic;

namespace WinUI.TableView;

public partial class TableView
{
    // EXPERIMENTAL: Hierarchical rows scaffolding. Off by default for back-compat.

    public static readonly DependencyProperty IsHierarchicalEnabledProperty =
        DependencyProperty.Register(
            nameof(IsHierarchicalEnabled),
            typeof(bool),
            typeof(TableView),
            new PropertyMetadata(false, OnIsHierarchicalEnabledChanged));

    public static readonly DependencyProperty IndentSizeProperty =
        DependencyProperty.Register(
            nameof(IndentSize),
            typeof(double),
            typeof(TableView),
            new PropertyMetadata(16d, OnIndentSizeChanged));

    // Bindable paths for common scenarios (optional; use ChildrenSelector if you prefer code)
    public static readonly DependencyProperty ChildrenPathProperty =
        DependencyProperty.Register(
            nameof(ChildrenPath),
            typeof(string),
            typeof(TableView),
            new PropertyMetadata(null, OnHierarchyBindingChanged));

    public static readonly DependencyProperty HasChildrenPathProperty =
        DependencyProperty.Register(
            nameof(HasChildrenPath),
            typeof(string),
            typeof(TableView),
            new PropertyMetadata(null, OnHierarchyBindingChanged));

    public static readonly DependencyProperty IsExpandedPathProperty =
        DependencyProperty.Register(
            nameof(IsExpandedPath),
            typeof(string),
            typeof(TableView),
            new PropertyMetadata(null, OnHierarchyBindingChanged));

    // Code-based selector alternative to ChildrenPath
    public static readonly DependencyProperty ChildrenSelectorProperty =
        DependencyProperty.Register(
            nameof(ChildrenSelector),
            typeof(Func<object, IEnumerable>),
            typeof(TableView),
            new PropertyMetadata(null, OnHierarchyBindingChanged));

    public bool IsHierarchicalEnabled
    {
        get => (bool)GetValue(IsHierarchicalEnabledProperty);
        set => SetValue(IsHierarchicalEnabledProperty, value);
    }

    public double IndentSize
    {
        get => (double)GetValue(IndentSizeProperty);
        set => SetValue(IndentSizeProperty, value);
    }

    public string? ChildrenPath
    {
        get => (string?)GetValue(ChildrenPathProperty);
        set => SetValue(ChildrenPathProperty, value);
    }

    public string? HasChildrenPath
    {
        get => (string?)GetValue(HasChildrenPathProperty);
        set => SetValue(HasChildrenPathProperty, value);
    }

    public string? IsExpandedPath
    {
        get => (string?)GetValue(IsExpandedPathProperty);
        set => SetValue(IsExpandedPathProperty, value);
    }

    public Func<object, IEnumerable>? ChildrenSelector
    {
        get => (Func<object, IEnumerable>?)GetValue(ChildrenSelectorProperty);
        set => SetValue(ChildrenSelectorProperty, value);
    }

    public event EventHandler<TableViewRowExpansionChangedEventArgs>? RowExpanded;
    public event EventHandler<TableViewRowExpansionChangedEventArgs>? RowCollapsed;

    private static void OnIsHierarchicalEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TableView tv)
        {
            tv.RebuildHierarchyView();
        }
    }

    private static void OnIndentSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TableView tv && tv.IsHierarchicalEnabled)
        {
            // Visual indentation application will be done alongside expander visuals.
        }
    }

    private static void OnHierarchyBindingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TableView tv && tv.IsHierarchicalEnabled)
        {
            tv.RebuildHierarchyView();
        }
    }

    // Placeholder: flattening adapter will plug in here when hierarchy is active.
    private void RebuildHierarchyView()
    {
        // No-op for now when hierarchy is disabled or adapter not yet wired.
    }

    internal void RaiseExpansionChanged(object item, int index, bool isExpanded)
    {
        var args = new TableViewRowExpansionChangedEventArgs(item, index, isExpanded);
        if (isExpanded)
        {
            RowExpanded?.Invoke(this, args);
        }
        else
        {
            RowCollapsed?.Invoke(this, args);
        }
    }
}

public sealed class TableViewRowExpansionChangedEventArgs : EventArgs
{
    public TableViewRowExpansionChangedEventArgs(object item, int index, bool isExpanded)
    {
        Item = item;
        Index = index;
        IsExpanded = isExpanded;
    }

    public object Item { get; }
    public int Index { get; }
    public bool IsExpanded { get; }
}
