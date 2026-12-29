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
import { u as A, __tla as __tla_0 } from "./hooks-DkTJQOZE.js";
import { a as F, __tla as __tla_1 } from "./monitor-X57rrk2f.js";
import { d as ie, v as Y, q as i, J as H, L as re, aO as ue, r as d, j as ce, o as v, h as P, i as p, f as t, b as o, g as L, e as J, c as g, U as u, V as I, w as de, Q as ve, R as fe, Y as me, __tla as __tla_2 } from "./index-ouWdieYA.js";
let De;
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
  let pe, _e, ge, xe, he, ye, we, be, Ve, ke, Le, Ce, Be, Ee, Ne, ze, Ie, Se, K, Te;
  pe = {
    class: "flex flex-col h-full gap-3"
  };
  _e = {
    class: "flex flex-wrap items-center justify-between gap-2"
  };
  ge = {
    class: "flex flex-wrap items-center gap-2"
  };
  xe = {
    class: "flex flex-wrap items-center gap-3"
  };
  he = {
    class: "flex items-center gap-1.5 text-xs text-gray-600"
  };
  ye = t("span", null, "\u81EA\u52A8\u8F6E\u8BE2", -1);
  we = {
    class: "flex items-center gap-1.5 text-xs text-gray-600"
  };
  be = t("span", null, "\u8DDF\u968F\u5E95\u90E8", -1);
  Ve = {
    key: 0,
    class: "flex flex-wrap items-center justify-between gap-2 px-3 py-2 rounded bg-gray-50 dark:bg-gray-800 text-xs text-gray-600 dark:text-gray-300 border border-gray-200 dark:border-gray-700"
  };
  ke = {
    class: "flex items-center gap-2 min-w-0"
  };
  Le = {
    class: "font-mono break-all"
  };
  Ce = {
    class: "flex flex-wrap items-center gap-3 shrink-0"
  };
  Be = {
    key: 0
  };
  Ee = {
    key: 0,
    class: "h-full flex flex-col items-center justify-center text-gray-400 gap-2"
  };
  Ne = {
    class: "text-sm font-sans text-gray-300"
  };
  ze = {
    class: "text-xs font-sans text-gray-500"
  };
  Ie = {
    key: 1,
    class: "h-full flex items-center justify-center text-gray-500 font-sans"
  };
  Se = {
    class: "inline-block w-10 text-right pr-2 select-none text-gray-500"
  };
  K = 5e3;
  Te = 2500;
  De = ie({
    __name: "LogViewerDrawer",
    props: {
      visible: {
        type: Boolean
      },
      service: {}
    },
    emits: [
      "update:visible"
    ],
    setup(Q, { emit: X }) {
      const m = Q, G = X, y = Y({
        get: () => m.visible,
        set: (e) => G("update:visible", e)
      }), x = i("stdout"), C = i(200), B = i(true), S = i(true), w = i(""), b = i(false), T = i(false), a = i(null), s = i([]), _ = i(null), V = i(false), h = i(""), $ = i(null);
      let E = null, f = 0;
      const U = Y(() => {
        const e = w.value.trim().toLowerCase();
        return e ? s.value.filter((l) => l.toLowerCase().includes(e)) : s.value;
      });
      function W(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function k() {
        E !== null && (clearInterval(E), E = null);
      }
      function D() {
        k(), !(!y.value || !B.value || !m.service) && (E = setInterval(() => {
          Z();
        }, Te));
      }
      function M() {
        return __async(this, null, function* () {
          if (!S.value) return;
          yield me();
          const e = $.value;
          e && (e.scrollTop = e.scrollHeight);
        });
      }
      function N() {
        return __async(this, null, function* () {
          var _a, _b, _c, _d, _e2;
          if (!m.service) return;
          const e = ++f;
          b.value = true, h.value = "", V.value = false;
          try {
            const l = yield F(m.service.id, {
              stream: x.value,
              tailLines: C.value
            });
            if (e !== f) return;
            const c = l.data;
            a.value = c, s.value = c.fileExists ? [
              ...c.lines
            ] : [], _.value = c.fileExists ? c.nextOffset : 0, yield M();
          } catch (l) {
            if (e !== f) return;
            h.value = ((_c = (_b = (_a = l == null ? void 0 : l.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = l == null ? void 0 : l.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (l == null ? void 0 : l.message) || "\u52A0\u8F7D\u65E5\u5FD7\u5931\u8D25";
          } finally {
            e === f && (b.value = false);
          }
        });
      }
      function Z() {
        return __async(this, null, function* () {
          var _a, _b, _c, _d, _e2, _f;
          if (!y.value || !m.service || b.value || T.value) return;
          const e = f;
          T.value = true;
          try {
            const l = ((_a = a.value) == null ? void 0 : _a.fileExists) && _.value !== null ? _.value : void 0, c = yield F(m.service.id, {
              stream: x.value,
              tailLines: C.value,
              offset: l
            });
            if (e !== f) return;
            const r = c.data;
            if (a.value = r, h.value = "", !r.fileExists) {
              _.value = 0;
              return;
            }
            r.truncated ? (V.value = true, s.value = [
              ...r.lines
            ]) : r.lines.length > 0 && (l === void 0 ? s.value = [
              ...r.lines
            ] : (s.value = [
              ...s.value,
              ...r.lines
            ], s.value.length > K && (s.value = s.value.slice(s.value.length - K)))), _.value = r.nextOffset, (r.lines.length > 0 || r.truncated) && (yield M());
          } catch (l) {
            if (e !== f) return;
            h.value = ((_d = (_c = (_b = l == null ? void 0 : l.response) == null ? void 0 : _b.data) == null ? void 0 : _c.error) == null ? void 0 : _d.message) || ((_f = (_e2 = l == null ? void 0 : l.response) == null ? void 0 : _e2.data) == null ? void 0 : _f.message) || (l == null ? void 0 : l.message) || "\u589E\u91CF\u62C9\u53D6\u65E5\u5FD7\u5931\u8D25";
          } finally {
            T.value = false;
          }
        });
      }
      function ee() {
        s.value = [], V.value = false;
      }
      function le() {
        s.value = [], _.value = null, N();
      }
      return H(() => {
        var _a;
        return [
          m.visible,
          (_a = m.service) == null ? void 0 : _a.id
        ];
      }, ([e, l]) => {
        e && l ? (x.value = "stdout", w.value = "", s.value = [], a.value = null, _.value = null, N().then(() => {
          D();
        })) : (f++, k());
      }), H(B, (e) => {
        e && y.value ? D() : k();
      }), re(() => {
        f++, k();
      }), ue(() => {
        k();
      }), (e, l) => {
        var _a, _b;
        const c = d("el-radio-button"), r = d("el-radio-group"), z = d("el-option"), te = d("el-select"), ae = d("el-input"), O = d("el-switch"), j = d("el-button"), se = d("el-tag"), q = d("el-alert"), ne = d("el-drawer"), oe = ce("loading");
        return v(), P(ne, {
          modelValue: y.value,
          "onUpdate:modelValue": l[6] || (l[6] = (n) => y.value = n),
          title: `\u5B9E\u65F6\u65E5\u5FD7 \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "72%",
          "destroy-on-close": ""
        }, {
          default: p(() => [
            t("div", pe, [
              t("div", _e, [
                t("div", ge, [
                  o(r, {
                    modelValue: x.value,
                    "onUpdate:modelValue": l[0] || (l[0] = (n) => x.value = n),
                    size: "small",
                    onChange: le
                  }, {
                    default: p(() => [
                      o(c, {
                        value: "stdout"
                      }, {
                        default: p(() => [
                          L("\u6807\u51C6\u8F93\u51FA (stdout)")
                        ]),
                        _: 1
                      }),
                      o(c, {
                        value: "stderr"
                      }, {
                        default: p(() => [
                          L("\u9519\u8BEF\u8F93\u51FA (stderr)")
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue"
                  ]),
                  o(te, {
                    modelValue: C.value,
                    "onUpdate:modelValue": l[1] || (l[1] = (n) => C.value = n),
                    size: "small",
                    class: "!w-[125px]",
                    onChange: N
                  }, {
                    default: p(() => [
                      o(z, {
                        value: 100,
                        label: "\u6700\u8FD1 100 \u884C"
                      }),
                      o(z, {
                        value: 200,
                        label: "\u6700\u8FD1 200 \u884C"
                      }),
                      o(z, {
                        value: 500,
                        label: "\u6700\u8FD1 500 \u884C"
                      }),
                      o(z, {
                        value: 1e3,
                        label: "\u6700\u8FD1 1000 \u884C"
                      })
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue"
                  ]),
                  o(ae, {
                    modelValue: w.value,
                    "onUpdate:modelValue": l[2] || (l[2] = (n) => w.value = n),
                    size: "small",
                    clearable: "",
                    placeholder: "\u5173\u952E\u8BCD\u8FC7\u6EE4...",
                    class: "!w-[200px]"
                  }, null, 8, [
                    "modelValue"
                  ])
                ]),
                t("div", xe, [
                  t("div", he, [
                    ye,
                    o(O, {
                      modelValue: B.value,
                      "onUpdate:modelValue": l[3] || (l[3] = (n) => B.value = n),
                      size: "small"
                    }, null, 8, [
                      "modelValue"
                    ])
                  ]),
                  t("div", we, [
                    be,
                    o(O, {
                      modelValue: S.value,
                      "onUpdate:modelValue": l[4] || (l[4] = (n) => S.value = n),
                      size: "small"
                    }, null, 8, [
                      "modelValue"
                    ])
                  ]),
                  o(j, {
                    size: "small",
                    icon: J(A)("ep:refresh"),
                    loading: b.value,
                    onClick: N
                  }, {
                    default: p(() => [
                      L(" \u91CD\u8F7D\u5C3E\u884C ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon",
                    "loading"
                  ]),
                  o(j, {
                    size: "small",
                    icon: J(A)("ri:delete-bin-line"),
                    onClick: ee
                  }, {
                    default: p(() => [
                      L(" \u6E05\u5C4F ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon"
                  ])
                ])
              ]),
              a.value ? (v(), g("div", Ve, [
                t("div", ke, [
                  o(se, {
                    size: "small",
                    type: a.value.fileExists ? "success" : "info"
                  }, {
                    default: p(() => [
                      L(u(a.value.fileExists ? "\u6587\u4EF6\u5B58\u5728" : "\u6682\u65E0\u65E5\u5FD7\u6587\u4EF6"), 1)
                    ]),
                    _: 1
                  }, 8, [
                    "type"
                  ]),
                  t("span", Le, u(a.value.filePath), 1)
                ]),
                t("div", Ce, [
                  t("span", null, "\u5927\u5C0F\uFF1A" + u(W(a.value.fileLength)), 1),
                  t("span", null, "\u7F16\u7801\uFF1A" + u(a.value.encoding), 1),
                  t("span", null, "\u5DF2\u663E\u793A\uFF1A" + u(U.value.length) + " / " + u(s.value.length) + " \u884C", 1),
                  a.value.lastModifiedTime ? (v(), g("span", Be, " \u66F4\u65B0\uFF1A" + u(a.value.lastModifiedTime), 1)) : I("", true)
                ])
              ])) : I("", true),
              V.value ? (v(), P(q, {
                key: 1,
                type: "info",
                "show-icon": "",
                title: "\u68C0\u6D4B\u5230\u65E5\u5FD7\u6587\u4EF6\u53D1\u751F\u8F6E\u8F6C\u6216\u622A\u65AD\uFF0C\u5DF2\u81EA\u52A8\u91CD\u7F6E\u8BFB\u53D6\u504F\u79FB\u5E76\u62C9\u53D6\u6700\u65B0\u65E5\u5FD7\u3002",
                onClose: l[5] || (l[5] = (n) => V.value = false)
              })) : I("", true),
              h.value ? (v(), P(q, {
                key: 2,
                type: "error",
                "show-icon": "",
                title: h.value,
                closable: false
              }, null, 8, [
                "title"
              ])) : I("", true),
              de((v(), g("div", {
                ref_key: "logContainerRef",
                ref: $,
                class: "flex-1 min-h-[380px] overflow-auto rounded border border-gray-800 bg-[#14171f] text-[#e5e7eb] font-mono text-xs leading-5 p-3"
              }, [
                a.value && !a.value.fileExists ? (v(), g("div", Ee, [
                  t("div", Ne, " \u5F53\u524D\u6682\u65E0 " + u(x.value) + " \u65E5\u5FD7\u6587\u4EF6 ", 1),
                  t("div", ze, " \u670D\u52A1\u5C1A\u672A\u8FD0\u884C\u8F93\u51FA\u65E5\u5FD7\uFF0C\u6216\u5C1A\u672A\u751F\u6210\u8BE5\u8DEF\u5F84\u6587\u4EF6\uFF1A" + u(a.value.filePath), 1)
                ])) : U.value.length === 0 ? (v(), g("div", Ie, u(w.value.trim() ? "\u6CA1\u6709\u5339\u914D\u5F53\u524D\u5173\u952E\u8BCD\u7684\u65E5\u5FD7\u884C" : "\u65E5\u5FD7\u6587\u4EF6\u5F53\u524D\u4E3A\u7A7A"), 1)) : (v(true), g(ve, {
                  key: 2
                }, fe(U.value, (n, R) => (v(), g("div", {
                  key: R,
                  class: "whitespace-pre-wrap break-all hover:bg-white/5 px-1 rounded"
                }, [
                  t("span", Se, u(R + 1), 1),
                  t("span", null, u(n), 1)
                ]))), 128))
              ])), [
                [
                  oe,
                  b.value
                ]
              ])
            ])
          ]),
          _: 1
        }, 8, [
          "modelValue",
          "title"
        ]);
      };
    }
  });
}));
export {
  De as _,
  __tla
};
