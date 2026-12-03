(function () {
  "use strict";

  const PAYLOAD_URL = "De03Payload.zip";
  const RESERVED_WINDOWS_NAMES = /^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])(\..*)?$/i;

  const form = document.getElementById("exportForm");
  const folderInput = document.getElementById("folderName");
  const folderPreview = document.getElementById("folderPreview");
  const folderError = document.getElementById("folderError");
  const sqlPreset = document.getElementById("sqlPreset");
  const customSqlInput = document.getElementById("customSqlServer");
  const btnDownloadZip = document.getElementById("btnDownloadZip");
  const btnExportDir = document.getElementById("btnExportDir");
  const btnDownloadSql = document.getElementById("btnDownloadSql");
  const linkDesktopTool = document.getElementById("linkDesktopTool");
  const progressFill = document.getElementById("progressFill");
  const statusText = document.getElementById("statusText");

  let cachedPayloadZip = null;
  let isBusy = false;

  function validateFolderName(rawValue) {
    const name = (rawValue || "").trim();
    if (!name) {
      return { valid: false, name: "", message: "Vui lòng nhập tên thư mục chính." };
    }
    if (name === "." || name === "..") {
      return { valid: false, name, message: "Tên thư mục không được là '.' hoặc '..'." };
    }
    if (/[\\/:*?"<>|\x00-\x1f]/.test(name)) {
      return {
        valid: false,
        name,
        message: 'Tên thư mục không được chứa ký tự \\ / : * ? " < > |'
      };
    }
    if (name.endsWith(".")) {
      return { valid: false, name, message: "Tên thư mục Windows không được kết thúc bằng dấu chấm '.'." };
    }
    if (RESERVED_WINDOWS_NAMES.test(name)) {
      return { valid: false, name, message: "Tên thư mục trùng với tên thiết bị dành riêng của Windows." };
    }
    return { valid: true, name, message: "" };
  }

  function escapeXmlAttr(value) {
    return value
      .replace(/&/g, "&amp;")
      .replace(/"/g, "&quot;")
      .replace(/</g, "&lt;")
      .replace(/>/g, "&gt;");
  }

  function getSelectedSqlServer() {
    const mode = sqlPreset.value;
    if (mode === "auto") {
      return null;
    }
    if (mode === "custom") {
      const custom = customSqlInput.value.trim();
      return custom ? custom : null;
    }
    return mode;
  }

  function patchAppConfigXml(xmlText, serverName) {
    if (!serverName) {
      return xmlText;
    }

    const newConnStr =
      "data source=" +
      serverName.trim() +
      ";initial catalog=QLSach_ThiWinform_2026;integrated security=True;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework";

    return xmlText.replace(
      /(<add\b[^>]*\bname\s*=\s*"QLSachContext"[^>]*\bconnectionString\s*=\s*")[^"]*(")/i,
      function (_match, prefix, suffix) {
        return prefix + escapeXmlAttr(newConnStr) + suffix;
      }
    );
  }

  function setStatus(message, percent, state) {
    statusText.textContent = message;
    statusText.classList.remove("ok", "err");
    if (state === "ok") {
      statusText.classList.add("ok");
    } else if (state === "err") {
      statusText.classList.add("err");
    }

    if (typeof percent === "number") {
      progressFill.style.width = Math.max(0, Math.min(100, percent)) + "%";
    }
  }

  function setBusy(busy) {
    isBusy = busy;
    folderInput.disabled = busy;
    sqlPreset.disabled = busy;
    customSqlInput.disabled = busy;
    btnDownloadZip.disabled = busy;
    btnDownloadSql.disabled = busy;
    btnExportDir.disabled = busy || typeof window.showDirectoryPicker !== "function";
  }

  function updateFolderPreview() {
    const check = validateFolderName(folderInput.value);
    if (check.valid) {
      folderInput.classList.remove("invalid");
      folderError.hidden = true;
      folderError.textContent = "";
      folderPreview.innerHTML =
        "Sẽ tạo: <code>" +
        escapeHtml(check.name) +
        "/De03.sln</code> và <code>" +
        escapeHtml(check.name) +
        ".zip</code>";
    } else {
      folderInput.classList.add("invalid");
      folderError.hidden = false;
      folderError.textContent = check.message;
    }
    return check;
  }

  function escapeHtml(text) {
    const div = document.createElement("div");
    div.textContent = text;
    return div.innerHTML;
  }

  async function loadSourcePayloadZip() {
    if (cachedPayloadZip) {
      return cachedPayloadZip;
    }

    setStatus("Đang tải gói mã nguồn bài thi (khoảng 13 MB)...", 15);
    const response = await fetch(PAYLOAD_URL, { cache: "no-cache" });
    if (!response.ok) {
      throw new Error("Không tải được " + PAYLOAD_URL + " (HTTP " + response.status + ").");
    }

    const arrayBuffer = await response.arrayBuffer();
    setStatus("Đang đọc cấu trúc gói bài thi...", 40);
    cachedPayloadZip = await window.JSZip.loadAsync(arrayBuffer);
    return cachedPayloadZip;
  }

  function triggerBlobDownload(blob, filename) {
    const url = URL.createObjectURL(blob);
    const a = document.createElement("a");
    a.href = url;
    a.download = filename;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    setTimeout(() => URL.revokeObjectURL(url), 10000);
  }

  async function handleDownloadZip() {
    if (isBusy) {
      return;
    }

    const check = updateFolderPreview();
    if (!check.valid) {
      folderInput.focus();
      return;
    }

    if (sqlPreset.value === "custom" && !customSqlInput.value.trim()) {
      setStatus("Vui lòng nhập tên SQL Server tùy chỉnh hoặc chọn 'Tự động phát hiện'.", 0, "err");
      customSqlInput.focus();
      return;
    }

    setBusy(true);
    try {
      const sourceZip = await loadSourcePayloadZip();
      const outZip = new window.JSZip();
      const selectedSql = getSelectedSqlServer();

      setStatus("Đang đóng gói thư mục '" + check.name + "'...", 60);

      const entryNames = Object.keys(sourceZip.files);
      for (const relName of entryNames) {
        const entry = sourceZip.files[relName];
        if (entry.dir) {
          continue;
        }

        const targetPath = check.name + "/" + relName;
        if (relName.toLowerCase() === "de03/app.config" && selectedSql) {
          const xmlText = await entry.async("string");
          const patchedXml = patchAppConfigXml(xmlText, selectedSql);
          outZip.file(targetPath, patchedXml);
        } else {
          const bytes = await entry.async("uint8array");
          outZip.file(targetPath, bytes, { binary: true });
        }
      }

      setStatus("Đang tạo file " + check.name + ".zip...", 75);
      const outBlob = await outZip.generateAsync(
        {
          type: "blob",
          compression: "DEFLATE",
          compressionOptions: { level: 5 }
        },
        metadata => {
          const pct = 75 + Math.round((metadata.percent / 100) * 24);
          progressFill.style.width = pct + "%";
        }
      );

      triggerBlobDownload(outBlob, check.name + ".zip");
      setStatus(
        "Hoàn tất! Đã tải '" + check.name + ".zip'. Giải nén và mở De03.sln trong Visual Studio để chạy.",
        100,
        "ok"
      );
    } catch (err) {
      setStatus("Có lỗi xảy ra: " + (err && err.message ? err.message : String(err)), 0, "err");
    } finally {
      setBusy(false);
    }
  }

  async function writeFileToDirectory(rootHandle, relParts, content) {
    let dirHandle = rootHandle;
    for (let i = 0; i < relParts.length - 1; i++) {
      dirHandle = await dirHandle.getDirectoryHandle(relParts[i], { create: true });
    }
    const fileHandle = await dirHandle.getFileHandle(relParts[relParts.length - 1], { create: true });
    const writable = await fileHandle.createWritable();
    try {
      await writable.write(content);
    } finally {
      await writable.close();
    }
  }

  async function handleExportDirectory() {
    if (isBusy) {
      return;
    }

    if (typeof window.showDirectoryPicker !== "function") {
      setStatus("Trình duyệt hiện tại không hỗ trợ xuất thẳng thư mục. Vui lòng dùng nút 'Xuất & Tải file ZIP'.", 0, "err");
      return;
    }

    const check = updateFolderPreview();
    if (!check.valid) {
      folderInput.focus();
      return;
    }

    if (sqlPreset.value === "custom" && !customSqlInput.value.trim()) {
      setStatus("Vui lòng nhập tên SQL Server tùy chỉnh hoặc chọn 'Tự động phát hiện'.", 0, "err");
      customSqlInput.focus();
      return;
    }

    let pickedParent;
    try {
      pickedParent = await window.showDirectoryPicker({ mode: "readwrite" });
    } catch (err) {
      if (err && err.name === "AbortError") {
        return;
      }
      setStatus("Không thể mở hộp thoại chọn thư mục: " + err.message, 0, "err");
      return;
    }

    setBusy(true);
    try {
      const sourceZip = await loadSourcePayloadZip();
      const selectedSql = getSelectedSqlServer();
      const targetRoot = await pickedParent.getDirectoryHandle(check.name, { create: true });

      const fileEntries = Object.keys(sourceZip.files).filter(name => !sourceZip.files[name].dir);
      let done = 0;

      for (const relName of fileEntries) {
        const entry = sourceZip.files[relName];
        const parts = relName.split("/").filter(Boolean);

        if (relName.toLowerCase() === "de03/app.config" && selectedSql) {
          const xmlText = await entry.async("string");
          const patched = patchAppConfigXml(xmlText, selectedSql);
          await writeFileToDirectory(targetRoot, parts, patched);
        } else {
          const bytes = await entry.async("uint8array");
          await writeFileToDirectory(targetRoot, parts, bytes);
        }

        done++;
        const pct = 45 + Math.round((done / fileEntries.length) * 55);
        setStatus("Đang ghi file (" + done + "/" + fileEntries.length + "): " + relName, pct);
      }

      setStatus(
        "Hoàn tất! Đã xuất thẳng thư mục '" + check.name + "'. Hãy mở De03.sln trong Visual Studio và nhấn F5.",
        100,
        "ok"
      );
    } catch (err) {
      setStatus("Lỗi ghi thư mục: " + (err && err.message ? err.message : String(err)), 0, "err");
    } finally {
      setBusy(false);
    }
  }

  async function handleDownloadSql() {
    if (isBusy) {
      return;
    }
    setBusy(true);
    try {
      const sourceZip = await loadSourcePayloadZip();
      const sqlEntry = sourceZip.file("QLSach_ThiWinform_2026.sql");
      if (!sqlEntry) {
        throw new Error("Không tìm thấy QLSach_ThiWinform_2026.sql trong gói tài nguyên.");
      }
      const sqlText = await sqlEntry.async("string");
      const blob = new Blob([sqlText], { type: "text/plain;charset=utf-8" });
      triggerBlobDownload(blob, "QLSach_ThiWinform_2026.sql");
      setStatus("Đã tải QLSach_ThiWinform_2026.sql.", 100, "ok");
    } catch (err) {
      setStatus("Lỗi tải SQL: " + (err && err.message ? err.message : String(err)), 0, "err");
    } finally {
      setBusy(false);
    }
  }

  function setupDesktopToolLink() {
    const host = window.location.hostname || "";
    if (/\.github\.io$/i.test(host)) {
      const owner = host.replace(/\.github\.io$/i, "");
      const pathParts = window.location.pathname.split("/").filter(Boolean);
      const repo = pathParts.length > 0 ? pathParts[0] : host;
      linkDesktopTool.href = "https://github.com/" + owner + "/" + repo + "/raw/HEAD/Tool_De03.exe";
      linkDesktopTool.hidden = false;
    }
  }

  folderInput.addEventListener("input", updateFolderPreview);

  sqlPreset.addEventListener("change", function () {
    const isCustom = sqlPreset.value === "custom";
    customSqlInput.hidden = !isCustom;
    if (isCustom) {
      customSqlInput.focus();
    }
  });

  form.addEventListener("submit", function (e) {
    e.preventDefault();
    handleDownloadZip();
  });

  btnExportDir.addEventListener("click", handleExportDirectory);
  btnDownloadSql.addEventListener("click", handleDownloadSql);

  if (typeof window.showDirectoryPicker !== "function") {
    btnExportDir.disabled = true;
    btnExportDir.title = "Tính năng này chỉ hỗ trợ trên Chrome / Edge (HTTPS hoặc localhost)";
  }

  updateFolderPreview();
  setupDesktopToolLink();
})();
