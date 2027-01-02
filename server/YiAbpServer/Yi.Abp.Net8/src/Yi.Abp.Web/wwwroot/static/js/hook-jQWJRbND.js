var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e) {
        reject(e);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e) {
        reject(e);
      }
    };
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { aR as r, y as R, q as i, A as P, B as j, b as S, r as H, aM as O, aP as Y, aA as s, bf as I, aX as _, Y as F, a4 as V, aS as W, ad as G, al as X, __tla as __tla_0 } from "./index-BcuqSTbG.js";
import { _ as J, __tla as __tla_1 } from "./form.vue_vue_type_script_setup_true_lang-CdSg-j66.js";
import { u as K, __tla as __tla_2 } from "./hooks-Bo7fuXUF.js";
let se;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_2;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  const Q = (a) => r.request("get", "/fileRecord/getFileRecords", {
    params: a
  }), Z = (a) => r.request("get", "/fileRecord/getFileRecordForEdit", {
    params: {
      id: a
    }
  }), ee = (a) => r.request("post", "/fileRecord/createFileRecord", {
    data: a
  }), te = (a) => r.request("put", "/fileRecord/updateFileRecord", {
    data: a
  }), ae = (a) => r.request("delete", "/fileRecord/deleteFileRecord", {
    params: {
      id: a
    }
  }), ne = (a) => r.request("post", "/fileRecord/changeFileRecordActiveStatus", {
    data: a
  });
  se = function(a) {
    const c = R({
      filter: "",
      tag: "",
      skipCount: 1,
      maxResultCount: 10
    }), h = i(), v = i(), y = i([]), C = i(false), p = i(false), u = i({}), A = i(false), x = i(false), { switchStyle: k } = K(), o = R({
      total: 0,
      pageSize: 10,
      currentPage: 1,
      background: true
    }), $ = [
      {
        label: "\u5E8F\u53F7",
        width: 60,
        cellRenderer: (e) => S("span", null, [
          (o.currentPage - 1) * o.pageSize + e.$index + 1
        ])
      },
      {
        label: "\u6587\u4EF6\u540D\u79F0",
        prop: "fileName",
        minWidth: 150
      },
      {
        label: "\u6269\u5C55\u540D",
        prop: "fileExtension"
      },
      {
        label: "\u7C7B\u578B",
        prop: "fileType",
        minWidth: 150
      },
      {
        label: "\u5927\u5C0F(M)",
        prop: "fileSize",
        formatter: ({ fileSize: e }) => e.toFixed(2)
      },
      {
        label: "\u7248\u672C",
        prop: "version"
      },
      {
        label: "\u6807\u7B7E",
        prop: "tag"
      },
      {
        label: "\u72B6\u6001",
        cellRenderer: (e) => {
          var _a;
          return S(H("el-switch"), {
            size: e.props.size === "small" ? "small" : "default",
            loading: (_a = u.value[e.index]) == null ? void 0 : _a.loading,
            modelValue: e.row.isActive,
            "onUpdate:modelValue": (t) => e.row.isActive = t,
            "active-value": true,
            "inactive-value": false,
            "active-text": "\u5DF2\u542F\u7528",
            "inactive-text": "\u5DF2\u505C\u7528",
            "inline-prompt": true,
            style: k.value,
            onChange: () => z(e)
          }, null);
        }
      },
      {
        label: "\u5907\u6CE8",
        prop: "remark"
      },
      {
        sortable: "custom",
        label: "\u521B\u5EFA\u65F6\u95F4",
        prop: "creationTime",
        minWidth: 160,
        formatter: ({ creationTime: e }) => O(e).format("YYYY-MM-DD HH:mm:ss")
      },
      {
        label: "\u64CD\u4F5C",
        fixed: "right",
        width: 210,
        slot: "operation"
      }
    ];
    function z(_0) {
      return __async(this, arguments, function* ({ row: e, index: t }) {
        Y.confirm(`\u786E\u8BA4\u8981<strong>${e.isActive === false ? "\u505C\u7528" : "\u542F\u7528"}</strong><strong style='color:var(--el-color-primary)'>${e.fileName}</strong>\u5417?`, "\u7CFB\u7EDF\u63D0\u793A", {
          confirmButtonText: "\u786E\u5B9A",
          cancelButtonText: "\u53D6\u6D88",
          type: "warning",
          dangerouslyUseHTMLString: true,
          draggable: true
        }).then(() => __async(this, null, function* () {
          u.value[t] = Object.assign({}, u.value[t], {
            loading: true
          }), yield ne({
            id: e.id
          }), u.value[t] = Object.assign({}, u.value[t], {
            loading: false
          }), s(`\u5DF2${e.isActive === false ? "\u505C\u7528" : "\u542F\u7528"}${e.fileName}`, {
            type: "success"
          });
        })).catch(() => {
          e.isActive === false ? e.isActive = true : e.isActive = false;
        });
      });
    }
    function N(e) {
      return __async(this, null, function* () {
        yield ae(e.id), s(`\u60A8\u5220\u9664\u4E86\u6587\u4EF6\u540D\u79F0\u4E3A${e.fileName}\u7684\u8FD9\u6761\u6570\u636E`, {
          type: "success"
        }), l();
      });
    }
    function D(e) {
      s("\u6B63\u5728\u4E0B\u8F7D\uFF0C\u8BF7\u7A0D\u540E...", {
        type: "info"
      }), I.get(_().getBaseUrl + e.downloadPath, {
        responseType: "blob"
      }).then((t) => {
        const d = new Blob([
          t.data
        ], {
          type: e.fileType
        }), n = document.createElement("a"), f = window.URL.createObjectURL(d), m = `${e.fileName}.${e.fileExtension}`;
        n.style.display = "none", n.href = f, n.download = m, document.body.appendChild(n), n.click(), document.body.removeChild(n), window.URL.revokeObjectURL(f), s("\u4E0B\u8F7D\u6210\u529F", {
          type: "success",
          duration: 3500
        });
      }).catch((t) => {
        s("\u4E0B\u8F7D\u5931\u8D25", {
          type: "error"
        });
      });
    }
    function T(e) {
      c.maxResultCount = e, o.pageSize = e, F(() => {
        l();
      });
    }
    function w(e) {
      c.skipCount = e, o.currentPage = e, F(() => {
        l();
      });
    }
    function E({ prop: e, order: t }) {
      c.sorting = `${e} ${t === "ascending" ? "ASC" : "DESC"}`, l();
    }
    function M(e) {
    }
    function l() {
      return __async(this, null, function* () {
        p.value = true;
        const { data: e } = yield Q(V(c));
        y.value = e.items, o.total = e.totalCount, p.value = false;
      });
    }
    const q = (e) => {
      e && (e.resetFields(), l());
    };
    function L(e = "\u65B0\u589E", t) {
      return __async(this, null, function* () {
        var _a, _b, _c, _d, _e, _f, _g, _h, _i, _j;
        let d = null;
        e == "\u4FEE\u6539" && (d = (yield Z(t == null ? void 0 : t.id)).data), W({
          title: `${e}\u6587\u4EF6`,
          props: {
            formInline: {
              id: (_a = t == null ? void 0 : t.id) != null ? _a : "",
              fileName: (_b = t == null ? void 0 : t.fileName) != null ? _b : "",
              fileType: (_c = t == null ? void 0 : t.fileType) != null ? _c : "",
              fileSize: (_d = t == null ? void 0 : t.fileSize) != null ? _d : "",
              fileExtension: (_e = t == null ? void 0 : t.fileExtension) != null ? _e : "",
              fileGuidName: (_f = d == null ? void 0 : d.fileGuidName) != null ? _f : "",
              tag: (_g = t == null ? void 0 : t.tag) != null ? _g : "",
              remark: (_h = t == null ? void 0 : t.remark) != null ? _h : "",
              isActive: (_i = t == null ? void 0 : t.isActive) != null ? _i : true,
              isAuthorization: (_j = t == null ? void 0 : t.isAuthorization) != null ? _j : true
            }
          },
          width: "40%",
          draggable: true,
          fullscreen: G(),
          fullscreenIcon: true,
          closeOnClickModal: false,
          contentRenderer: () => X(J, {
            ref: v
          }),
          beforeSure: (n, { options: f }) => {
            const m = v.value.getRef(), g = f.props.formInline;
            function b() {
              s(`\u60A8${e}\u4E86\u6587\u4EF6\u540D\u79F0\u4E3A${g.fileName}\u7684\u8FD9\u6761\u6570\u636E`, {
                type: "success"
              }), n(), l();
            }
            m.validate((B) => __async(this, null, function* () {
              B && (e === "\u65B0\u589E" ? (yield ee(g), b()) : (yield te(g), b()));
            }));
          }
        });
      });
    }
    function U({ row: { id: e } }) {
      var _a;
      return {
        cursor: "pointer",
        background: e === ((_a = h.value) == null ? void 0 : _a.id) ? "var(--el-fill-color-light)" : ""
      };
    }
    return P(() => __async(this, null, function* () {
    })), {
      form: c,
      isShow: C,
      curRow: h,
      loading: p,
      columns: $,
      rowStyle: U,
      dataList: y,
      pagination: o,
      isExpandAll: A,
      isSelectAll: x,
      onSearch: l,
      resetForm: q,
      openDialog: L,
      handleDownload: D,
      handleDelete: N,
      transformI18n: j,
      handleSortChange: E,
      handleSelectionChange: M,
      handleSizeChange: T,
      handleCurrentChange: w
    };
  };
}));
export {
  __tla,
  se as useFile
};
