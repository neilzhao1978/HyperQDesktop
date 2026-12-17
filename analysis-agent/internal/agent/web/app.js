'use strict';
const $ = id => document.getElementById(id);
const t = I18n.t;
I18n.apply();
const retrying = new Set();

async function api(path, options = {}) {
  const headers = { 'Accept': 'application/json' };
  if (options.body) headers['Content-Type'] = 'application/json';
  const response = await fetch(path, { ...options, headers, cache: 'no-store' });
  const body = await response.json().catch(() => ({}));
  if (!response.ok) throw new Error(body.message || t('requestFailed', { status: response.status }));
  return body;
}

function element(tag, className, text) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (text !== undefined && text !== '') node.textContent = text;
  return node;
}

const time = value => new Date(value).toLocaleString(I18n.locale);

function renderKvRow(label, value, badgeState, badgeText, subText) {
  const item = element('div', 'kv-item', '');
  const head = element('div', 'kv-head', '');
  head.append(
    element('span', 'kv-label', label),
    element('span', `state ${badgeState}`, badgeText)
  );
  item.append(head, element('div', 'kv-value', value || t('cfgNotSet')));
  if (subText) {
    item.append(element('div', 'kv-sub', subText));
  }
  return item;
}

function renderConfig(cfg, dbPath) {
  const rows = [
    renderKvRow(
      t('cfgSource'),
      cfg.configPath,
      cfg.configFound ? 'lic-ok' : 'lic-empty',
      t(cfg.configFound ? 'pathOk' : 'pathMissing')
    ),
    renderKvRow(
      t('cfgStressFolder'),
      cfg.stressDataPath,
      cfg.stressDataPath && cfg.stressDataExists ? 'lic-ok' : 'lic-empty',
      t(cfg.stressDataPath && cfg.stressDataExists ? 'pathOk' : 'pathMissing')
    ),
    renderKvRow(
      t('cfgRestFolder'),
      cfg.restDataPath,
      cfg.restDataPath && cfg.restDataExists ? 'lic-ok' : 'lic-empty',
      t(cfg.restDataPath && cfg.restDataExists ? 'pathOk' : 'pathMissing')
    ),
    renderKvRow(
      t('cfgReportDir'),
      cfg.reportOutputDir || t('cfgBesideBsp'),
      cfg.reportOutputDir ? 'lic-ok' : '',
      t(cfg.reportOutputDir ? 'pathOk' : 'pathDefault')
    ),
    renderKvRow(
      t('cfgSaveExcel'),
      t(cfg.saveExcel ? 'cfgSaveExcelOn' : 'cfgSaveExcelOff'),
      cfg.saveExcel ? 'lic-ok' : '',
      t(cfg.saveExcel ? 'cfgEnabled' : 'cfgDisabled')
    ),
    renderKvRow(
      t('cfgStressCli'),
      cfg.stressToolDir,
      cfg.stressToolsReady ? 'lic-ok' : 'lic-empty',
      t(cfg.stressToolsReady ? 'pathOk' : 'pathMissing'),
      'HyperQAnalysisCli.exe · HyperQReportCli.exe'
    ),
    renderKvRow(
      t('cfgRestCli'),
      cfg.restToolDir,
      cfg.restToolsReady ? 'lic-ok' : 'lic-empty',
      t(cfg.restToolsReady ? 'pathOk' : 'pathMissing'),
      'HyperQAnalysisRestCli.exe · HyperQReportRestCli.exe'
    ),
    renderKvRow(
      t('cfgLicenseThreshold'),
      cfg.licenseLowThreshold > 0
        ? t('cfgThresholdValue', { count: cfg.licenseLowThreshold })
        : t('cfgThresholdDisabled'),
      cfg.licenseLowThreshold > 0 ? 'lic-ok' : '',
      t(cfg.licenseLowThreshold > 0 ? 'pathOk' : 'pathDefault')
    ),
    renderKvRow(
      t('cfgDbPath'),
      dbPath,
      dbPath ? 'lic-ok' : 'lic-empty',
      t(dbPath ? 'pathOk' : 'pathMissing')
    )
  ];
  $('config-list').replaceChildren(...rows);
}

function renderLicenseRow(titleKey, lic, skipLicense, threshold) {
  const row = element('div', 'lic-row', '');
  const left = element('div', '', '');
  left.append(element('div', 'lic-title', t(titleKey)));
  if (lic && lic.machineId) {
    left.append(element('div', 'lic-sub', t('machineId', { id: lic.machineId })));
  }
  let pillText = t('licNone');
  let pillClass = 'state lic-empty';
  if (skipLicense) {
    pillText = t('licSkipped');
    pillClass = 'state lic-ok';
  } else if (lic && lic.licensed) {
    if (lic.unlimited) {
      pillText = t('licUnlimited');
      pillClass = 'state lic-ok';
    } else if (lic.remaining > 0) {
      pillText = t('licRemaining', { count: lic.remaining });
      pillClass = (threshold > 0 && lic.remaining < threshold) ? 'state waiting' : 'state lic-ok';
    }
  }
  row.append(left, element('span', pillClass, pillText));
  return row;
}

function renderStatus(status) {
  $('state').textContent = t(status.ready ? 'ready' : 'notReady');
  $('state').className = status.ready ? 'pill' : 'pill warn';
  $('version').textContent = `v${status.version}`;

  renderConfig(status.config || {}, status.dbPath || '');

  const counts = status.counts || {};
  const tiles = [
    ['countSucceeded', counts.succeeded || 0],
    ['countActive', (counts.queued || 0) + (counts.analyzing || 0) + (counts.reporting || 0)],
    ['countWaiting', counts.waiting || 0],
    ['countProblem', (counts.failed || 0) + (counts.no_license || 0)]
  ].map(([label, value]) => {
    const tile = element('div', 'count', '');
    tile.append(element('strong', '', String(value)), element('span', '', t(label)));
    return tile;
  });
  $('counts').replaceChildren(...tiles);

  const lic = status.license || {};
  const threshold = (status.config && typeof status.config.licenseLowThreshold === 'number')
    ? status.config.licenseLowThreshold : 20;
  $('licenses').replaceChildren(
    renderLicenseRow('licStress', lic.stress, lic.skipLicense, threshold),
    renderLicenseRow('licRest', lic.rest, lic.skipLicense, threshold)
  );

  const lowParts = [];
  if (!lic.skipLicense && threshold > 0) {
    if (lic.stress && lic.stress.licensed && !lic.stress.unlimited && lic.stress.remaining < threshold) {
      lowParts.push(t('licLowStressPart', { count: lic.stress.remaining }));
    }
    if (lic.rest && lic.rest.licensed && !lic.rest.unlimited && lic.rest.remaining < threshold) {
      lowParts.push(t('licLowRestPart', { count: lic.rest.remaining }));
    }
  }
  const warnEl = $('license-warning');
  if (lowParts.length) {
    warnEl.textContent = t('licLowBanner', { parts: lowParts.join(I18n.locale === 'zh-CN' ? '，' : ', '), threshold });
    warnEl.hidden = false;
  } else {
    warnEl.textContent = '';
    warnEl.hidden = true;
  }

  const scan = status.scan || {};
  $('last-scan').textContent = scan.lastScanAt ? t('lastScan', { time: time(scan.lastScanAt) }) : t('noScan');
  $('problems').replaceChildren(...(scan.errors || []).map(err => element('p', 'problem', I18n.error(err))));

  const skipped = (scan.skipped || []).map(file => {
    const row = element('div', 'row', '');
    const info = element('div', '', '');
    info.append(
      element('div', 'name', file.name),
      element('div', 'meta', file.path),
      element('div', 'meta', I18n.error(file.reason))
    );
    row.append(info);
    return row;
  });
  if (!skipped.length) skipped.push(element('p', 'empty', t('noSkipped')));
  $('skipped').replaceChildren(...skipped);
}

function renderAnalysis(item) {
  const row = element('div', 'row', '');
  const info = element('div', '', '');
  const details = [
    item.finishedAt ? t('finishedAt', { time: time(item.finishedAt) }) : t('found', { time: time(item.createdAt) })
  ];
  if (item.attempts) details.push(t('attempts', { count: item.attempts }));
  if (item.state === 'succeeded') details.push(t(item.xlsxPath ? 'outputsReady' : 'outputsReadyPdfOnly'));

  info.append(
    element('div', 'name', item.fileName),
    element('div', 'meta', item.sourcePath),
    element('div', 'meta', details.join(' · '))
  );
  if (item.pdfPath) {
    info.append(element('div', 'meta', t('reportPath', { path: item.pdfPath })));
  }
  if (item.summary) {
    info.append(element('div', 'meta ok', item.summary));
  }
  if (item.lastError) {
    info.append(element('div', 'meta error', I18n.error(item.lastError)));
  }

  const side = element('div', 'side', '');
  const badges = element('div', 'badges', '');
  if (item.testType) {
    const typeKey = item.testType.toLowerCase() === 'stress' ? 'typeStress' : 'typeRest';
    badges.append(element('span', 'state', t(typeKey)));
  }
  badges.append(element('span', `state ${item.state}`, t(`state${item.state}`)));
  side.append(badges);

  if (['failed', 'no_license', 'waiting'].includes(item.state)) {
    const retry = element('button', 'secondary', t('retry'));
    retry.type = 'button';
    retry.disabled = retrying.has(item.id);
    retry.addEventListener('click', async () => {
      retrying.add(item.id);
      retry.disabled = true;
      try {
        await api(`/api/analyses/${item.id}/retry`, { method: 'POST', body: '{}' });
        $('analyses-status').textContent = t('retryQueued');
        await refresh();
      } catch (error) {
        $('analyses-status').textContent = I18n.error(error.message);
      } finally {
        retrying.delete(item.id);
        retry.disabled = false;
      }
    });
    side.append(retry);
  }
  row.append(info, side);
  return row;
}

async function refresh() {
  try {
    const status = await api('/api/status');
    renderStatus(status);
    const list = await api('/api/analyses?limit=20');
    const items = list.items || [];
    const rows = items.map(renderAnalysis);
    if (!rows.length) rows.push(element('p', 'empty', t('noAnalyses')));
    $('analyses').replaceChildren(...rows);
    if ($('analyses-status').textContent === t('agentOffline')) $('analyses-status').textContent = '';
  } catch (error) {
    $('analyses-status').textContent = t('agentOffline');
  }
}

$('scan-now').addEventListener('click', async () => {
  $('scan-now').disabled = true;
  try {
    await api('/api/scan', { method: 'POST', body: '{}' });
    $('config-status').className = 'hint ok';
    $('config-status').textContent = t('scanTriggered');
    setTimeout(refresh, 400);
  } catch (error) {
    $('config-status').className = 'hint error';
    $('config-status').textContent = I18n.error(error.message);
  } finally {
    $('scan-now').disabled = false;
  }
});

$('reload-config').addEventListener('click', async () => {
  $('reload-config').disabled = true;
  try {
    await refresh();
    $('config-status').className = 'hint ok';
    $('config-status').textContent = t('configReloaded');
  } finally {
    $('reload-config').disabled = false;
  }
});

$('refresh').addEventListener('click', refresh);
refresh();
setInterval(refresh, 5000);
