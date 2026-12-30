'use strict';
const $ = id => document.getElementById(id);
const t = I18n.t;

const PAGES = ['overview', 'uploads', 'skipped', 'settings', 'rules'];
const retrying = new Set();
const forcing = new Set();

let loaded = false;
let currentPage = 'overview';
let lastStatus = null;
let lastUploads = [];
let agentOffline = false;
let uploadFilter = 'ALL';
let uploadQuery = '';
let skippedQuery = '';

function element(tag, className, text) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (text !== undefined && text !== '') node.textContent = text;
  return node;
}

const formatTime = value => new Date(value).toLocaleString(I18n.locale);

async function api(path, options = {}) {
  const headers = { 'Accept': 'application/json' };
  if (options.body) headers['Content-Type'] = 'application/json';
  const response = await fetch(path, { ...options, headers, cache: 'no-store' });
  const body = await response.json().catch(() => ({}));
  if (!response.ok) throw new Error(body.message || t('requestFailed', { status: response.status }));
  return body;
}

/* Navigation & Mobile Drawer */
function pageFromHash() {
  const raw = (location.hash || '').replace(/^#/, '').trim().toLowerCase();
  return PAGES.includes(raw) ? raw : 'overview';
}

function setDrawerOpen(open) {
  $('sidebar').classList.toggle('open', open);
  $('sidebar-backdrop').hidden = !open;
  $('menu-toggle').setAttribute('aria-expanded', String(open));
}

function applyPage(page, scrollToTop = true) {
  currentPage = PAGES.includes(page) ? page : 'overview';
  document.querySelectorAll('[data-page-panel]').forEach(panel => {
    panel.hidden = panel.dataset.pagePanel !== currentPage;
  });
  document.querySelectorAll('.nav-item[data-page]').forEach(link => {
    const active = link.dataset.page === currentPage;
    link.classList.toggle('active', active);
    if (active) link.setAttribute('aria-current', 'page');
    else link.removeAttribute('aria-current');
  });
  setDrawerOpen(false);
  if (scrollToTop) window.scrollTo(0, 0);
}

function navigate(page) {
  const target = PAGES.includes(page) ? page : 'overview';
  if (location.hash !== `#${target}`) {
    location.hash = target;
  } else {
    applyPage(target);
  }
}

window.addEventListener('hashchange', () => applyPage(pageFromHash()));

document.querySelectorAll('.nav-item[data-page], [data-nav]').forEach(link => {
  link.addEventListener('click', () => {
    setDrawerOpen(false);
  });
});

$('menu-toggle').addEventListener('click', () => {
  setDrawerOpen(!$('sidebar').classList.contains('open'));
});
$('sidebar-backdrop').addEventListener('click', () => setDrawerOpen(false));
document.addEventListener('keydown', event => {
  if (event.key === 'Escape') setDrawerOpen(false);
});

/* Language Switcher */
function rerenderAll() {
  I18n.apply();
  if (agentOffline) {
    renderOfflineState();
  }
  if (lastStatus) {
    renderStatus(lastStatus);
    updateTokenHint(lastStatus.settings);
  }
  renderUploadsViews();
}

document.querySelectorAll('.lang-btn').forEach(btn => {
  btn.addEventListener('click', () => {
    I18n.setLocale(btn.dataset.lang);
    rerenderAll();
  });
});

/* Settings Form */
function syncAutoUploadUI(tokenSet) {
  const enabled = $('auto-upload').checked;
  for (const id of ['server-url', 'org-id', 'org-name', 'token']) {
    $(id).disabled = !enabled;
  }
  $('server-url').required = enabled;
  $('org-id').required = enabled;
  $('token').required = enabled && !tokenSet;
  $('check').disabled = !enabled;
  $('service-fields').classList.toggle('is-disabled', !enabled);
  $('auto-upload-hint').hidden = enabled;
}

$('auto-upload').addEventListener('change', () => {
  syncAutoUploadUI(Boolean(lastStatus?.settings?.tokenSet));
});

function formValues() {
  return {
    serverUrl: $('server-url').value,
    orgId: $('org-id').value,
    orgName: $('org-name').value,
    token: $('token').value,
    autoUploadDisabled: !$('auto-upload').checked,
    folder1: $('folder1').value,
    folder2: $('folder2').value,
    folder3: $('folder3').value,
    folder4: $('folder4').value,
    folder5: $('folder5').value,
    folder5IncludeSubfolders: $('folder5-subfolders').checked,
    includeSubfolders: $('subfolders').checked
  };
}

function updateTokenHint(settings) {
  if (!settings) return;
  $('token-hint').textContent = settings.tokenSet
    ? (settings.tokenHint ? t('tokenSaved', { hint: settings.tokenHint }) : t('tokenSavedNoHint'))
    : t('tokenMissing');
}

function fillForm(settings) {
  $('auto-upload').checked = !settings.autoUploadDisabled;
  $('server-url').value = settings.serverUrl || '';
  $('org-id').value = settings.orgId || '';
  $('org-name').value = settings.orgName || '';
  $('folder1').value = settings.folder1 || '';
  $('folder2').value = settings.folder2 || '';
  $('folder3').value = settings.folder3 || '';
  $('folder4').value = settings.folder4 || '';
  $('folder5').value = settings.folder5 || '';
  $('folder5-subfolders').checked = settings.folder5IncludeSubfolders !== false;
  $('subfolders').checked = settings.includeSubfolders;
  $('token').value = '';
  syncAutoUploadUI(Boolean(settings.tokenSet));
  updateTokenHint(settings);
}

$('settings').addEventListener('submit', async event => {
  event.preventDefault();
  $('save').disabled = true;
  $('settings-status').className = 'hint flush';
  $('settings-status').textContent = t('saving');
  try {
    const saved = await api('/api/settings', { method: 'PUT', body: JSON.stringify(formValues()) });
    fillForm(saved);
    $('settings-status').className = 'hint flush ok';
    $('settings-status').textContent = t(saved.autoUploadDisabled ? 'savedNoUpload' : 'saved');
    await refresh();
  } catch (error) {
    $('settings-status').className = 'hint flush error';
    $('settings-status').textContent = I18n.error(error.message);
  } finally {
    $('save').disabled = false;
  }
});

$('check').addEventListener('click', async () => {
  $('check').disabled = true;
  $('settings-status').className = 'hint flush';
  $('settings-status').textContent = t('checking');
  try {
    const result = await api('/api/check', { method: 'POST', body: JSON.stringify(formValues()) });
    $('settings-status').className = `hint flush ${result.ok ? 'ok' : 'error'}`;
    $('settings-status').textContent = I18n.error(result.message) + (!result.ok && result.httpStatus ? ` (HTTP ${result.httpStatus})` : '');
  } catch (error) {
    $('settings-status').className = 'hint flush error';
    $('settings-status').textContent = I18n.error(error.message);
  } finally {
    $('check').disabled = false;
  }
});

/* Upload Filtering Helpers */
function matchesFilter(upload, filter) {
  switch (filter) {
    case 'UPLOADED': return upload.status === 'UPLOADED';
    case 'ACTIVE': return ['PENDING', 'UPLOADING', 'WAITING'].includes(upload.status);
    case 'RETRY': return upload.status === 'RETRY';
    case 'PROBLEM': return ['REJECTED', 'MISSING'].includes(upload.status);
    default: return true;
  }
}

function matchesUploadQuery(upload, query) {
  if (!query) return true;
  const hay = [
    upload.fileName,
    upload.path,
    upload.examId,
    upload.orgName,
    upload.orgId,
    upload.message,
    upload.waveforms,
    upload.serverStatus
  ].filter(Boolean).join(' ').toLowerCase();
  return hay.includes(query);
}

/* Rendering: Status, Sidebar, Overview, Skipped */
function renderOfflineState() {
  $('offline-banner').textContent = t('agentOffline');
  $('offline-banner').hidden = false;
  $('state').textContent = t('offline');
  $('state-dot').className = 'status-dot error';
  $('mobile-state').textContent = t('offline');
  $('mobile-state').className = 'pill error';
}

function renderProblems(container, problemsMap) {
  const entries = Object.entries(problemsMap || {});
  container.replaceChildren(...entries.map(([folder, problem]) =>
    element('p', 'problem', `${folder}: ${I18n.error(problem)}`)
  ));
}

function renderConfigSummary(settings, dbPath) {
  const tokenText = settings.tokenSet
    ? (settings.tokenHint ? t('tokenSummarySaved', { hint: settings.tokenHint }) : t('tokenSummarySavedNoHint'))
    : t('tokenSummaryMissing');
  const orgDisplay = settings.orgName
    ? (settings.orgId ? `${settings.orgName} (${settings.orgId})` : settings.orgName)
    : settings.orgId;

  const items = [
    [t('autoUploadSummary'), settings.autoUploadDisabled ? t('autoUploadOff') : t('autoUploadOn'), false],
    [t('serverUrl'), settings.serverUrl, true],
    [t('orgName'), orgDisplay, false],
    [t('token'), tokenText, false]
  ];
  if (settings.folder5) {
    items.push([t('folder5'), settings.folder5, true]);
    items.push([t('folder5SubfoldersSummary'), settings.folder5IncludeSubfolders !== false ? t('subfoldersOn') : t('subfoldersOff'), false]);
  }
  items.push([t('folder1'), settings.folder1, true]);
  if (settings.folder2) {
    items.push([t('folder2'), settings.folder2, true]);
  }
  if (settings.folder3) {
    items.push([t('folder3'), settings.folder3, true]);
  }
  if (settings.folder4) {
    items.push([t('folder4'), settings.folder4, true]);
  }
  items.push([t('subfoldersSummary'), settings.includeSubfolders ? t('subfoldersOn') : t('subfoldersOff'), false]);
  items.push([t('dbPath'), dbPath, true]);

  const nodes = items.map(([label, value, mono]) => {
    const row = element('div', 'kv-item');
    row.append(element('span', 'kv-label', label));
    const valNode = element('span', value ? (mono ? 'kv-value mono' : 'kv-value') : 'kv-value empty-val', value || t('notSet'));
    row.append(valNode);
    return row;
  });
  $('config-summary').replaceChildren(...nodes);
}

function renderSkipped(scan) {
  const list = scan.skipped || [];
  const total = scan.skippedTotal || list.length;
  const query = skippedQuery.trim().toLowerCase();

  $('skipped-summary').textContent = t('skippedCountTotal', { count: total });
  $('skipped-total').textContent = total > list.length ? t('skippedShown', { shown: list.length, total }) : '';

  const filtered = query ? list.filter(file => {
    const hay = [file.fileName, file.path, file.reason, I18n.error(file.reason)].join(' ').toLowerCase();
    return hay.includes(query);
  }) : list;

  const rows = filtered.map(file => {
    const row = element('div', 'row');
    const info = element('div');
    info.append(
      element('div', 'name', file.fileName),
      element('div', 'meta path', file.path),
      element('div', 'reason-box', I18n.error(file.reason))
    );
    row.append(info);
    if (file.canForceUpload) {
      const side = element('div', 'side');
      const button = element('button', 'secondary', t('forceUpload'));
      button.type = 'button';
      button.disabled = forcing.has(file.path);
      button.addEventListener('click', async () => {
        forcing.add(file.path);
        button.disabled = true;
        try {
          await api('/api/skipped/upload', { method: 'POST', body: JSON.stringify({ path: file.path }) });
          $('skipped-status').className = 'hint ok';
          $('skipped-status').textContent = t('forceUploadQueued');
          await refresh();
        } catch (error) {
          $('skipped-status').className = 'hint error';
          $('skipped-status').textContent = I18n.error(error.message);
        } finally {
          forcing.delete(file.path);
          button.disabled = false;
        }
      });
      side.append(button);
      row.append(side);
    }
    return row;
  });

  if (!rows.length) {
    rows.push(element('p', 'empty', list.length ? t('noMatchingSkipped') : t('noSkipped')));
  }
  $('skipped').replaceChildren(...rows);

  const badge = $('badge-skipped');
  if (total > 0) {
    badge.textContent = String(total);
    badge.className = 'nav-badge warn';
    badge.hidden = false;
  } else {
    badge.hidden = true;
  }

  const callout = $('overview-skipped-callout');
  if (total > 0) {
    $('overview-skipped-text').textContent = t('overviewSkippedCount', { count: total });
    callout.hidden = false;
  } else {
    callout.hidden = true;
  }
}

function renderStatus(status) {
  const ready = Boolean(status.ready);
  const settings = status.settings || {};
  const counts = status.counts || {};
  const scan = status.scan || {};

  // Sidebar & mobile status
  const stateKey = !ready ? 'notReady' : (settings.autoUploadDisabled ? 'readyNoUpload' : 'ready');
  $('state').textContent = t(stateKey);
  $('state-dot').className = ready ? 'status-dot ready' : 'status-dot warn';
  $('mobile-state').textContent = t(stateKey);
  $('mobile-state').className = ready ? 'pill' : 'pill warn';
  $('sidebar-org').textContent = settings.orgName || settings.orgId || t('sidebarNoOrg');
  const scanText = scan.lastScan ? t('lastScan', { time: formatTime(scan.lastScan) }) : t('noScan');
  $('sidebar-scan').textContent = scanText;
  $('version').textContent = `v${status.version}`;

  // Setup callout & settings badge
  $('setup-banner').hidden = ready;
  $('badge-settings').hidden = ready;

  // Problems on Overview & Skipped
  renderProblems($('overview-problems'), scan.problems);
  renderProblems($('skipped-problems'), scan.problems);

  // KPI tiles on Overview (clickable -> jumps to filtered Uploads page)
  const uploadedCount = counts.UPLOADED || 0;
  const activeCount = (counts.PENDING || 0) + (counts.UPLOADING || 0) + (counts.WAITING || 0);
  const retryCount = counts.RETRY || 0;
  const problemCount = (counts.REJECTED || 0) + (counts.MISSING || 0);

  const tileSpecs = [
    { key: 'countUPLOADED', value: uploadedCount, filter: 'UPLOADED', tone: uploadedCount > 0 ? 'tone-ok' : '' },
    { key: 'countActive', value: activeCount, filter: 'ACTIVE', tone: activeCount > 0 ? 'tone-warn' : '' },
    { key: 'countRETRY', value: retryCount, filter: 'RETRY', tone: retryCount > 0 ? 'tone-warn' : '' },
    { key: 'countProblem', value: problemCount, filter: 'PROBLEM', tone: problemCount > 0 ? 'tone-err' : '' }
  ];

  const tiles = tileSpecs.map(spec => {
    const tile = element('button', `count ${spec.tone}`.trim());
    tile.type = 'button';
    tile.append(element('strong', '', String(spec.value)), element('span', '', t(spec.key)));
    tile.addEventListener('click', () => {
      uploadFilter = spec.filter;
      renderUploadsViews();
      navigate('uploads');
    });
    return tile;
  });
  $('counts').replaceChildren(...tiles);

  // Uploads nav badge: prioritize problems/retries, otherwise show active or total recent
  const uploadsBadge = $('badge-uploads');
  if (problemCount > 0) {
    uploadsBadge.textContent = String(problemCount);
    uploadsBadge.className = 'nav-badge error';
    uploadsBadge.hidden = false;
  } else if (retryCount > 0) {
    uploadsBadge.textContent = String(retryCount);
    uploadsBadge.className = 'nav-badge warn';
    uploadsBadge.hidden = false;
  } else if (activeCount > 0) {
    uploadsBadge.textContent = String(activeCount);
    uploadsBadge.className = 'nav-badge warn';
    uploadsBadge.hidden = false;
  } else if (lastUploads.length > 0) {
    uploadsBadge.textContent = String(lastUploads.length);
    uploadsBadge.className = 'nav-badge';
    uploadsBadge.hidden = false;
  } else {
    uploadsBadge.hidden = true;
  }

  // Config summary & last scan
  renderConfigSummary(settings, status.dbPath || '');
  $('last-scan').textContent = scanText;

  // Skipped page & callout
  renderSkipped(scan);
}

/* Rendering: Uploads */
function renderUploadRow(upload, compact = false) {
  const row = element('div', 'row');
  const info = element('div');
  const details = [upload.uploadedAt ? t('uploadedAt', { time: formatTime(upload.uploadedAt) }) : t('found', { time: formatTime(upload.createdAt) })];
  if (upload.attempts) details.push(t('attempts', { count: upload.attempts }));
  if (!compact && upload.examId) details.push(t('exam', { id: upload.examId }));
  if (upload.serverStatus) details.push(t('serverStatus', { status: upload.serverStatus }));
  if (!compact && (upload.orgName || upload.orgId)) details.push(t('organization', { name: upload.orgName || upload.orgId }));

  info.append(element('div', 'name', upload.fileName));
  if (!compact) info.append(element('div', 'meta path', upload.path));
  info.append(element('div', 'meta', details.join(' · ')));
  if (!compact && upload.waveforms) info.append(element('div', 'meta', t('waveforms', { files: upload.waveforms })));
  if (upload.message) {
    const http = upload.httpStatus && upload.status !== 'UPLOADED' ? ` (HTTP ${upload.httpStatus})` : '';
    const next = upload.status === 'RETRY' || upload.status === 'WAITING' ? ` · ${t('nextAttempt', { time: formatTime(upload.nextAttemptAt) })}` : '';
    info.append(element('div', 'meta error', `${I18n.error(upload.message)}${http}${next}`));
  }

  const side = element('div', 'side');
  const badges = element('div', 'badges');
  const kindKey = upload.kind === 'XML' ? 'kindXML' : upload.kind === 'DAT' ? 'kindDAT' : upload.kind === 'CCT' ? 'kindCCT' : upload.kind === 'SZY' ? 'kindSZY' : 'kindPDF';
  badges.append(
    element('span', 'state', t(kindKey)),
    element('span', `state ${upload.status}`, t(`state${upload.status}`))
  );
  side.append(badges);

  const canRetry = ['RETRY', 'REJECTED', 'WAITING', 'MISSING'].includes(upload.status);
  const canReupload = upload.status === 'UPLOADED';
  if (!compact && (canRetry || canReupload)) {
    const action = canReupload ? 'reupload' : 'retry';
    const button = element('button', 'secondary', t(canReupload ? 'reupload' : 'retry'));
    button.type = 'button';
    button.disabled = retrying.has(upload.id);
    button.addEventListener('click', async () => {
      retrying.add(upload.id);
      button.disabled = true;
      try {
        await api(`/api/uploads/${upload.id}/${action}`, { method: 'POST', body: '{}' });
        $('uploads-status').className = 'hint ok';
        $('uploads-status').textContent = t(canReupload ? 'reuploadQueued' : 'retryQueued');
        await refresh();
      } catch (error) {
        $('uploads-status').className = 'hint error';
        $('uploads-status').textContent = I18n.error(error.message);
      } finally {
        retrying.delete(upload.id);
        button.disabled = false;
      }
    });
    side.append(button);
  }
  row.append(info, side);
  return row;
}

function renderUploadFilters() {
  const filters = [
    ['ALL', 'filterAll'],
    ['UPLOADED', 'filterUploaded'],
    ['ACTIVE', 'filterActive'],
    ['RETRY', 'filterRetry'],
    ['PROBLEM', 'filterProblem']
  ];
  const buttons = filters.map(([id, labelKey]) => {
    const count = lastUploads.filter(item => matchesFilter(item, id)).length;
    const btn = element('button', `filter-pill${uploadFilter === id ? ' active' : ''}`, t(labelKey, { count }));
    btn.type = 'button';
    btn.setAttribute('aria-pressed', String(uploadFilter === id));
    btn.addEventListener('click', () => {
      uploadFilter = id;
      renderUploadsViews();
    });
    return btn;
  });
  $('upload-filters').replaceChildren(...buttons);
}

function renderUploadsViews() {
  renderUploadFilters();

  // Full Uploads page
  const query = uploadQuery.trim().toLowerCase();
  const filtered = lastUploads.filter(item => matchesFilter(item, uploadFilter) && matchesUploadQuery(item, query));
  const fullRows = filtered.map(item => renderUploadRow(item, false));
  if (!fullRows.length) {
    fullRows.push(element('p', 'empty', lastUploads.length ? t('noMatchingUploads') : t('noUploads')));
  }
  $('uploads').replaceChildren(...fullRows);

  // Compact Recent Activity on Overview (top 5)
  const preview = lastUploads.slice(0, 5);
  $('overview-activity-sub').textContent = preview.length
    ? t('overviewRecentCount', { shown: preview.length, total: lastUploads.length })
    : '';
  const overviewRows = preview.map(item => renderUploadRow(item, true));
  if (!overviewRows.length) {
    overviewRows.push(element('p', 'empty', t('noUploads')));
  }
  $('overview-uploads').replaceChildren(...overviewRows);
}

$('uploads-search').addEventListener('input', event => {
  uploadQuery = event.target.value;
  renderUploadsViews();
});

$('skipped-search').addEventListener('input', event => {
  skippedQuery = event.target.value;
  if (lastStatus) renderSkipped(lastStatus.scan || {});
});

/* Data Polling */
async function refresh() {
  try {
    const [status, uploads] = await Promise.all([api('/api/status'), api('/api/uploads')]);
    agentOffline = false;
    $('offline-banner').hidden = true;
    lastStatus = status;
    lastUploads = uploads || [];
    if (!loaded) {
      fillForm(status.settings || {});
      loaded = true;
    }
    renderStatus(status);
    renderUploadsViews();
  } catch (_) {
    agentOffline = true;
    renderOfflineState();
  }
}

document.querySelectorAll('.refresh-btn').forEach(btn => {
  btn.addEventListener('click', refresh);
});

/* Boot */
I18n.apply();
applyPage(pageFromHash(), false);
refresh();
setInterval(refresh, 5000);
