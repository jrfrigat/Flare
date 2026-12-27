// Reads the computed styles of the hidden style probe into a plain snapshot of paints and metrics.
// The probe wears the real DataGrid classes and modifiers, so the active theme, its tokens and any
// user override resolve through the browser's own cascade: the renderer names no color and no length.

function pick(probe, name) {
    return probe.querySelector('[data-probe="' + name + '"]');
}

function px(value) {
    const n = parseFloat(value);
    return Number.isFinite(n) ? n : 0;
}

function color(cs, property) {
    return cs ? cs[property] : '';
}

function fontOf(cs) {
    if (!cs) return { css: '', transform: 'none' };
    const style = cs.fontStyle || 'normal';
    const weight = cs.fontWeight || '400';
    const size = cs.fontSize || '0px';
    const family = cs.fontFamily || '';
    return {
        css: style + ' ' + weight + ' ' + size + ' ' + family,
        transform: cs.textTransform || 'none',
    };
}

function borderOf(cs) {
    if (!cs) return { width: 0, color: '' };
    return { width: px(cs.borderBottomWidth), color: cs.borderBottomColor || '' };
}

export function readTheme(probe) {
    if (!probe) return null;
    const root = probe.querySelector('.flare-datagrid');
    const table = probe.querySelector('table');
    const th = pick(probe, 'th');
    const thContent = pick(probe, 'thContent');
    const thTwoLine = pick(probe, 'thTwoLine');
    const thTwoLineLabel = pick(probe, 'thTwoLineLabel');
    const subtitle = pick(probe, 'subtitle');
    const mutedCell = pick(probe, 'mutedCell');
    const disabledCell = pick(probe, 'disabledCell');
    const headerDisabled = pick(probe, 'headerDisabled');
    const sortIcon = pick(probe, 'sortIcon');
    const filterTh = pick(probe, 'filterTh');
    const rowNormal = pick(probe, 'rowNormal');
    const rowEven = pick(probe, 'rowEven');
    const rowSelected = pick(probe, 'rowSelected');
    const rowEditing = pick(probe, 'rowEditing');
    const cell = pick(probe, 'cell');
    const cellRange = pick(probe, 'cellRange');
    const cellActive = pick(probe, 'cellActive');
    const cellFrozen = pick(probe, 'cellFrozen');
    const hoverLayer = pick(probe, 'hoverLayer');
    const selectedHoverLayer = pick(probe, 'selectedHoverLayer');
    const sortableHover = pick(probe, 'sortableHover');
    const resizeSize = pick(probe, 'resizeSize');
    const resizeLine = pick(probe, 'resizeLine');
    const resizeLineActive = pick(probe, 'resizeLineActive');
    const divider = pick(probe, 'divider');
    const sortSize = pick(probe, 'sortSize');
    const filterTrigger = pick(probe, 'filterTrigger');
    const boolOn = pick(probe, 'boolOn');
    const boolOff = pick(probe, 'boolOff');
    const selectTh = pick(probe, 'selectTh');
    const checkboxOnLabel = pick(probe, 'checkboxOn');
    const checkboxOffLabel = pick(probe, 'checkboxOff');
    const checkMark = pick(probe, 'checkMark');
    if (!root || !th || !cell || !rowNormal) return null;

    const thCs = getComputedStyle(th);
    const cellCs = getComputedStyle(cell);
    const rowCs = getComputedStyle(rowNormal);
    const rootCs = document.documentElement ? getComputedStyle(document.documentElement) : null;
    const checkboxOnIndicator = checkboxOnLabel ? checkboxOnLabel.querySelector('.flare-checkbox__indicator') : null;
    const checkboxOffIndicator = checkboxOffLabel ? checkboxOffLabel.querySelector('.flare-checkbox__indicator') : null;
    const checkboxOnCs = checkboxOnIndicator ? getComputedStyle(checkboxOnIndicator) : null;
    const checkboxOffCs = checkboxOffIndicator ? getComputedStyle(checkboxOffIndicator) : null;
    const rowEditingCs = rowEditing ? getComputedStyle(rowEditing) : null;
    const rangeCs = cellRange ? getComputedStyle(cellRange) : null;
    const activeCs = cellActive ? getComputedStyle(cellActive) : null;
    const resizeLineCs = resizeLine ? getComputedStyle(resizeLine) : null;
    const resizeActiveCs = resizeLineActive ? getComputedStyle(resizeLineActive) : null;
    const dividerCs = divider ? getComputedStyle(divider) : null;
    const subtitleCs = subtitle ? getComputedStyle(subtitle) : null;
    const mutedCs = mutedCell ? getComputedStyle(mutedCell) : null;
    const disabledCs = disabledCell ? getComputedStyle(disabledCell) : null;
    const headerDisabledCs = headerDisabled ? getComputedStyle(headerDisabled) : null;
    const headerDisabledOpacityValue = headerDisabledCs ? parseFloat(headerDisabledCs.opacity) : 1;
    const classes = root.classList;

    return {
        striped: classes.contains('flare-datagrid--striped'),
        hoverable: classes.contains('flare-datagrid--hoverable'),
        bordered: classes.contains('flare-datagrid--bordered'),
        tableBg: table ? color(getComputedStyle(table), 'backgroundColor') : '',
        textColor: color(cellCs, 'color'),
        cellFont: fontOf(cellCs),
        cellPadT: px(cellCs.paddingTop),
        cellPadR: px(cellCs.paddingRight),
        cellPadB: px(cellCs.paddingBottom),
        cellPadL: px(cellCs.paddingLeft),
        rowHeight: rowNormal.getBoundingClientRect().height,
        headerBg: color(thCs, 'backgroundColor'),
        headerColor: color(thCs, 'color'),
        headerFont: fontOf(thCs),
        headerPadT: px(thCs.paddingTop),
        headerPadR: px(thCs.paddingRight),
        headerPadB: px(thCs.paddingBottom),
        headerPadL: px(thCs.paddingLeft),
        headerHeight: th.getBoundingClientRect().height,
        headerTwoLineHeight: thTwoLine ? thTwoLine.getBoundingClientRect().height : 0,
        headerTitleLineHeight: thTwoLineLabel ? thTwoLineLabel.getBoundingClientRect().height : 0,
        subtitleFont: fontOf(subtitleCs),
        subtitleHeight: subtitle ? subtitle.getBoundingClientRect().height : 0,
        subtitleColor: subtitleCs ? subtitleCs.color : '',
        mutedCellColor: mutedCs ? mutedCs.color : '',
        disabledCellBg: disabledCs ? disabledCs.backgroundColor : '',
        disabledCellColor: disabledCs ? disabledCs.color : '',
        headerDisabledOpacity: Number.isFinite(headerDisabledOpacityValue) && headerDisabledOpacityValue > 0
            ? Math.min(1, headerDisabledOpacityValue)
            : 1,
        headerGap: thContent ? px(getComputedStyle(thContent).columnGap) : 0,
        headerBorder: borderOf(thCs),
        cellBorder: borderOf(cellCs),
        stripeBg: rowEven ? color(getComputedStyle(rowEven), 'backgroundColor') : '',
        selectedRowBg: rowSelected ? color(getComputedStyle(rowSelected), 'backgroundColor') : '',
        editingRowBg: rowEditingCs ? color(rowEditingCs, 'backgroundColor') : '',
        hoverLayer: hoverLayer ? color(getComputedStyle(hoverLayer), 'backgroundColor') : '',
        selectedHoverLayer: selectedHoverLayer ? color(getComputedStyle(selectedHoverLayer), 'backgroundColor') : '',
        headerHoverBg: sortableHover ? color(getComputedStyle(sortableHover), 'backgroundColor') : '',
        headerHoverColor: sortableHover ? color(getComputedStyle(sortableHover), 'color') : '',
        rangeBg: rangeCs ? color(rangeCs, 'backgroundColor') : '',
        activeOutline: {
            width: activeCs ? px(activeCs.outlineWidth) : 0,
            style: activeCs ? activeCs.outlineStyle : 'none',
            color: activeCs ? activeCs.outlineColor : '',
            offset: activeCs ? px(activeCs.outlineOffset) : 0,
        },
        frozenBg: cellFrozen ? color(getComputedStyle(cellFrozen), 'backgroundColor') : '',
        filterBg: filterTh ? color(getComputedStyle(filterTh), 'backgroundColor') : '',
        filterBorder: filterTh ? borderOf(getComputedStyle(filterTh)) : { width: 0, color: '' },
        sortColor: sortIcon ? color(getComputedStyle(sortIcon), 'color') : '',
        sortSize: sortSize ? sortSize.getBoundingClientRect().width : 0,
        filterTriggerSize: filterTrigger ? filterTrigger.getBoundingClientRect().width : 0,
        boolOnColor: boolOn ? color(getComputedStyle(boolOn), 'color') : '',
        boolOffColor: boolOff ? color(getComputedStyle(boolOff), 'color') : '',
        boolIconSize: boolOn ? px(getComputedStyle(boolOn).fontSize) : 0,
        rootFontSize: rootCs ? px(rootCs.fontSize) : 16,
        headerFontSize: px(thCs.fontSize),
        selectWidth: selectTh ? selectTh.getBoundingClientRect().width : 0,
        checkbox: {
            size: checkboxOffCs ? px(checkboxOffCs.width) : 0,
            radius: checkboxOffCs ? px(checkboxOffCs.borderTopLeftRadius) : 0,
            borderWidth: checkboxOffCs ? px(checkboxOffCs.borderTopWidth) : 0,
            borderColor: checkboxOffCs ? checkboxOffCs.borderTopColor : '',
            checkedBg: checkboxOnCs ? checkboxOnCs.backgroundColor : '',
            checkedBorder: checkboxOnCs ? checkboxOnCs.borderTopColor : '',
            markColor: checkMark ? getComputedStyle(checkMark).color : '',
        },
        resizeSize: resizeSize ? resizeSize.getBoundingClientRect().width : 0,
        resizeLineWidth: resizeLineCs ? px(resizeLineCs.borderInlineEndWidth || resizeLineCs.borderRightWidth) : 0,
        resizeColor: resizeLineCs ? (resizeLineCs.borderInlineEndColor || resizeLineCs.borderRightColor || '') : '',
        resizeActiveColor: resizeActiveCs ? (resizeActiveCs.borderInlineEndColor || resizeActiveCs.borderRightColor || '') : '',
        dividerWidth: dividerCs ? px(dividerCs.borderInlineEndWidth || dividerCs.borderRightWidth) : 0,
        dividerColor: dividerCs ? (dividerCs.borderInlineEndColor || dividerCs.borderRightColor || '') : '',
        rowBaseBg: rowCs.backgroundColor,
    };
}
